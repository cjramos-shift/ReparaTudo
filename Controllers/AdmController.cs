using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Claims;
using AspNetCoreGeneratedDocument;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OAuth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Routing.Tree;
using Microsoft.EntityFrameworkCore;
using ReparaTudo.Models;
using X.PagedList;
using X.PagedList.Extensions;

namespace ReparaTudo.Controllers;

public class AdmController : Controller
{
    private ApplicationDbContext _context;

    public AdmController(ApplicationDbContext context)
    {
        _context = context;
    }

    [Authorize]
    public IActionResult Default(int? page, int pageSize = 30)
    {
        int pageNumber = page ?? 1; // Página atual ou 1 como padrão

        var ocorrencias = (from oh in _context.OCORRENCIA_HISTORICO
                           join o in _context.OCORRENCIA on oh.Ocorrencia equals o.Id
                           join u in _context.USUARIO on o.IdResponsavel equals u.Id into responsavelOcorrencia
                           from u in responsavelOcorrencia.DefaultIfEmpty()
                           join s in _context.STATUS on o.IdStatus equals s.Id
                           join h in _context.HISTORICO on oh.Historico equals h.Id
                           join ec in _context.ENDERECO_CLIENTE on o.IdEnderecoCliente equals ec.Id
                           join c in _context.CLIENTE on ec.IdCliente equals c.Id
                           group new { o, h, s, u, c } by o.Id into g // Agrupar por ocorrência
                           select new OcorrenciaViewModel
                           {
                               IdOcorrencia = g.Key, // O ID da ocorrência
                               Status = g.First().s.Descricao, // Status da ocorrência
                               Responsavel = g.First().u.Nome != null ? g.First().u.Nome : "Sem responsável", // Responsável
                               Cliente = g.First().c.Nome, // Nome do cliente
                               HistoricoDescricao = g.Min(x => x.h.Descricao), // Primeiro histórico baseado em alguma lógica (exemplo: o menor ID ou data)
                               DataCriacao = g.First().o.DataCriacao // Data de criação da ocorrência
                           }).OrderByDescending(x => x.DataCriacao) // Ordena por data de criação da ocorrência
                           .ToPagedList(pageNumber, pageSize); // Cria a paginação

        return View(ocorrencias);
    }

    [Authorize, HttpGet]
    public async Task<IActionResult> Cliente(int id)
    {
        var userProfile = User.FindFirst("Profile")?.Value;

        if (userProfile != "Adm")
        {
            return Unauthorized(); // Bloqueia usuários que não são Admin
        }

        var clienteEndereco = await _context.V_ENDERECO_CLIENTE.AsNoTracking().SingleOrDefaultAsync(x => x.ClienteId == id);

        if (clienteEndereco == null)
        {
            return NotFound("Cliente não encontrado.");
        }

        // Popula o dropdown com "Ativo" e "Inativo"
        ViewBag.StatusAtivo = new List<SelectListItem>
        {
            new SelectListItem { Text = "Ativo", Value = "true" },
            new SelectListItem { Text = "Inativo", Value = "false" }
        };

        return View(clienteEndereco);
    }

    [Authorize, HttpPost]
    public async Task<IActionResult> AtualizaCliente(V_EnderecoCliente model)
    {
        if (!ModelState.IsValid)
        {
            return View(model); // Retorna a mesma View se os dados forem inválidos
        }

        try
        {
            // Atualiza o cliente
            var cliente = await _context.CLIENTE.FindAsync(model.ClienteId);
            if (cliente != null)
            {
                cliente.Nome = model.Nome;
                cliente.CPF = model.Cpf;
                cliente.Email = model.Email;
                cliente.Telefone = model.Telefone;
                cliente.Celular = model.Celular;
                cliente.Ativo = model.Ativo;
            }

            // Atualiza o endereço
            var endereco = await _context.ENDERECO.FindAsync(model.EnderecoId);
            if (endereco != null)
            {
                endereco.CEP = model.Cep;
                endereco.Logradouro = model.Logradouro;
                endereco.Bairro = model.Bairro;
                endereco.Cidade = model.Cidade;
                endereco.Estado = model.Estado;
                endereco.Numero = model.Numero;
                endereco.Complemento = model.Complemento;
                endereco.Ativo = true;
            }

            // Salva as alterações no banco
            await _context.SaveChangesAsync();

            // Redireciona para uma página ou exibe uma mensagem de sucesso
            // return RedirectToAction("Cliente", new { id = model.ClienteId });
            return Json(new { success = true, message = "Cliente atualizado com sucesso." });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "O sistema não conseguiu atualizar as informações." });
        }
    }

    [Authorize]
    public IActionResult ListaClientes(int? page, int pageSize = 30)
    {
        var userProfile = User.FindFirst("Profile")?.Value;

        if (userProfile != "Adm")
        {
            return Unauthorized(); // Bloqueia usuários que não são Admin
        }

        int pageNumber = page ?? 1; // Página atual ou 1 como padrão

        var clientes = _context.V_CLIENTES.OrderBy(x => x.Nome).ToPagedList(pageNumber, pageSize); // Cria a paginação;
        return View(clientes);
    }

    [Authorize]
    public IActionResult ListaUsuarios()
    {
        var userProfile = User.FindFirst("Profile")?.Value;

        if (userProfile != "Adm")
        {
            return Unauthorized(); // Bloqueia usuários que não são Admin
        }

        return View();
    }

    [Authorize]
    public IActionResult Usuario()
    {
        var userProfile = User.FindFirst("Profile")?.Value;

        if (userProfile != "Adm")
        {
            return Unauthorized(); // Bloqueia usuários que não são Admin
        }

        return View();
    }

    public IActionResult Login()
    {
        return View();
    }

    [Authorize]
    public async Task<IActionResult> Ocorrencia(int id)
    {
        var ocorrencia = await _context.BuscarOcorrenciasPorId(id);

        if (ocorrencia != null)
        {
            var viewHistorico = _context.V_HISTORICO_OCORRENCIA.AsNoTracking().Where(x => x.Ocorrencia == id).OrderBy(y => y.DataOcorrencia).ToList();

            var grupos = new List<SelectListItem>
            {
                new SelectListItem { Value = "0", Text = "Selecione" }
            };

            grupos.AddRange(_context.GRUPO.Where(a => a.Ativo == true).Select(g => new SelectListItem { Value = g.Id.ToString(), Text = g.Descricao.ToString() }).ToList());

            var servicos = _context.GRUPO_SERVICO
                .Where(gs => gs.IdGrupo == ocorrencia.IdGrupo)
                .Join(_context.SERVICO,
                      gs => gs.IdServico,
                      s => s.Id,
                      (gs, s) => new SelectListItem
                      {
                          Value = s.Id.ToString(),
                          Text = s.Descricao
                      }).ToList();

            var responsaveis = _context.USUARIO.Select(u => new SelectListItem { Value = u.Id.ToString(), Text = u.Nome.ToString() }).ToList();
            var status = _context.STATUS.Where(a => a.Ativo == true).Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.Descricao.ToString() }).ToList();

            var anexos = _context.OCORRENCIA_HISTORICO
                .Where(oh => oh.Ocorrencia == id && oh.Anexo != null) // Filtra pelo ID da ocorrência e verifica se há anexos
                .Join(_context.ANEXO,
                      oh => oh.Anexo,  // Chave estrangeira na tabela OCORRENCIA_HISTORICO
                      a => a.Id,       // Chave primária na tabela ANEXO
                      (oh, a) => new   // Resultado da junção
                      {
                          NomeArquivo = a.Nome,
                          Id = a.Id,
                          Diretorio = a.Diretorio,
                          Extensao = a.Extensao,
                          DataCriacao = a.DataCriacao
                      }).ToList();

            ViewBag.Anexos = anexos;
            ViewBag.Responsaveis = new SelectList(responsaveis, "Value", "Text");
            ViewBag.Grupos = new SelectList(grupos, "Value", "Text");
            ViewBag.Servicos = new SelectList(servicos, "Value", "Text");
            ViewBag.Status = new SelectList(status, "Value", "Text");
            ViewBag.ListaHistorico = viewHistorico;
        }
        else
        {
            var erro = new Log
            {
                Descricao = $"O Objeto 'ocorrencia' está vazio. ID da ocorrência: {id}",
                Tipo = 2,
                Url = "Ocorrencia\\ID"
            };

            _context.SalvaLog(erro);
        }

        return View(ocorrencia);
    }

    [Authorize]
    public JsonResult GetServicosPorGrupo(int idGrupo)
    {
        var servicos = _context.GRUPO_SERVICO
            .Where(gs => gs.IdGrupo == idGrupo)
            .Join(_context.SERVICO,
                  gs => gs.IdServico,
                  s => s.Id,
                  (gs, s) => new SelectListItem
                  {
                      Value = s.Id.ToString(),
                      Text = s.Descricao
                  })
            .ToList();

        return Json(servicos);
    }

    [Authorize, HttpPost]
    public IActionResult SalvaOcorrencia(OcorrenciaViewModel ocorrencia)
    {
        if (ModelState.IsValid)
        {
            try
            {
                int idGrupoServico = _context.GRUPO_SERVICO.Where(gs => gs.IdGrupo == ocorrencia.IdGrupo && gs.IdServico == ocorrencia.IdServico).Select(gs => gs.Id).FirstOrDefault();
                var ocorrenciaAtualizada = _context.OCORRENCIA.FirstOrDefault(o => o.Id == ocorrencia.IdOcorrencia);

                var historico = new Historico
                {
                    Grupo = ocorrencia.IdGrupo,
                    Servico = ocorrencia.IdServico,
                    Descricao = ocorrencia.HistoricoDescricao
                };

                _context.HISTORICO.Add(historico);
                _context.SaveChanges();

                int idHistorico = historico.Id;

                var ocorrenciaHistorico = new OcorrenciaHistorico
                {
                    Historico = idHistorico,
                    Ocorrencia = ocorrencia.IdOcorrencia
                    // Anexo
                };

                _context.OCORRENCIA_HISTORICO.Add(ocorrenciaHistorico);
                _context.SaveChanges();

                if (ocorrenciaAtualizada != null)
                {

                    ocorrenciaAtualizada.IdGrupoServico = idGrupoServico;
                    ocorrenciaAtualizada.IdStatus = ocorrencia.IdStatus;
                    ocorrenciaAtualizada.IdResponsavel = ocorrencia.IdResponsavel;

                    _context.SaveChanges();
                }

                return Json(new { success = true, message = "Ocorrência salva com sucesso!" });
            }
            catch (Exception ex)
            {
                var erro = new Log
                {
                    Codigo = "500",
                    Descricao = ex.InnerException.Message,
                    Tipo = 2,
                    Url = "SalvaOcorrencia\\OcorrenciaViewModel"
                };

                _context.SalvaLog(erro);

                return Json(new { success = false, message = "O sistema não conseguiu atualizar as informações." });
            }
        }
        else
        {

            ModelState.AddModelError(string.Empty, "Ocorreu um erro ao salvar suas informações, verifique os campos preenchidos e tente novamente. \nCaso o erro persista, entre em contato conosco.");
            return Json(new { success = false, message = "Campos preenchidos de forma incorreta." });
        }
    }

    [Authorize, HttpGet]
    public async Task<IActionResult> DownloadAnexo(int anexoId, [FromServices] FtpService ftpService)
    {
        var anexo = await _context.ANEXO.FindAsync(anexoId);
        if (anexo == null)
            return NotFound("Anexo não encontrado.");

        var localPath = Path.Combine(Path.GetTempPath(), anexo.Nome);
        // Extrai o nome do arquivo com a extensão
        string fileNameWithExtension = Path.GetFileName(anexo.Diretorio);

        try
        {
            // Faz o download do arquivo do FTP
            await ftpService.DownloadFileAsync(anexo.Diretorio, localPath);

            // Retorna o arquivo para o cliente
            var fileBytes = await System.IO.File.ReadAllBytesAsync(localPath);
            return File(fileBytes, anexo.Extensao, fileNameWithExtension);
        }
        catch (Exception ex)
        {
            return NotFound("Erro ao baixar arquivo");
        }
        finally
        {
            // Remove o arquivo temporário
            if (System.IO.File.Exists(localPath))
                System.IO.File.Delete(localPath);
        }
    }

    [Authorize, HttpPost]
    public async Task<IActionResult> UploadAnexos(int ocorrenciaId, IEnumerable<IFormFile> files, [FromServices] FtpService ftpService)
    {
        if (files == null || !files.Any())
            return BadRequest("Nenhum arquivo enviado.");

        var anexosIds = new List<int>(); // Lista para armazenar os IDs dos anexos salvos

        foreach (var arquivo in files)
        {
            if (arquivo.Length == 0)
                continue;

            var fileName = ftpService.RemoveCaracterEspecial($"{Guid.NewGuid()}_{arquivo.FileName}");
            //var fileName = ftpService.RemoveCaracterEspecial($"{arquivo.FileName}");
            var filePath = $"Anexos/{ocorrenciaId}/{fileName}";
            var localPath = Path.Combine(Path.GetTempPath(), fileName);

            try
            {
                await ftpService.VerificaDiretorioFtp(filePath);

                // Salva temporariamente o arquivo no servidor
                using (var stream = new FileStream(localPath, FileMode.Create))
                {
                    await arquivo.CopyToAsync(stream);
                }

                // Faz upload para o FTP
                // await ftpService.UploadFileAsync(localPath, filePath);
                ftpService.UploadFile(localPath, filePath);

                // Salva no banco de dados
                var anexo = new Anexo
                {
                    Nome = arquivo.FileName,
                    Extensao = arquivo.ContentType,
                    Diretorio = filePath
                };

                _context.ANEXO.Add(anexo);
                await _context.SaveChangesAsync();

                anexosIds.Add(anexo.Id); // Adiciona o ID à lista

                // Salva o histórico com a referência ao anexo
                var historico = new OcorrenciaHistorico
                {
                    Ocorrencia = ocorrenciaId,
                    Anexo = anexo.Id
                };

                _context.OCORRENCIA_HISTORICO.Add(historico);
            }
            finally
            {
                // Remove o arquivo temporário
                if (System.IO.File.Exists(localPath))
                    System.IO.File.Delete(localPath);
            }
        }

        await _context.SaveChangesAsync();

        return Ok(new { Message = "Arquivos enviados com sucesso.", AnexosIds = anexosIds });
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (ModelState.IsValid)
        {
            var usuario = _context.USUARIO.FirstOrDefault(e => e.Login == model.Username);

            if (usuario == null)
            {
                ModelState.AddModelError(string.Empty, "Credenciais inválidas");
                return View(model);
            }

            bool senhaValida = BCrypt.Net.BCrypt.Verify(model.Password, usuario.Senha);

            if (!senhaValida)
            {
                ModelState.AddModelError(string.Empty, "Credenciais inválidas");
                return View(model);
            }

            var usuarioPerfil = _context.USUARIO_PERFIL.FirstOrDefault(e => e.IdUsuario == usuario.Id);

            if (usuarioPerfil == null)
            {
                ModelState.AddModelError(string.Empty, "Usuário contém erros no cadastro!");
                return View(model);
            }

            var perfil = _context.PERFIL.FirstOrDefault(e => e.Id == usuarioPerfil.IdPerfil);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, model.Username),
                new Claim("FullName", usuario.Nome),
                new Claim("Profile", perfil.Descricao)
            };

            if (!string.IsNullOrEmpty(usuario?.Email))
            {
                claims.Add(new Claim(ClaimTypes.Email, usuario.Email));
            }

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = model.RememberMe
            };

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity), authProperties);

            return RedirectToAction("Default", "Adm");
        }

        return View(model);
    }

    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }
}