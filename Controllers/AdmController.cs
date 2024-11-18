using System.Globalization;
using System.Linq;
using System.Security.Claims;
using AspNetCoreGeneratedDocument;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OAuth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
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
                           }).OrderByDescending(x => x.DataCriacao). // Ordena por data de criação da ocorrência
                           ToPagedList(pageNumber, pageSize); ; // Cria a paginação

        return View(ocorrencias);
    }

    [Authorize]
    public IActionResult Parametro()
    {
        var userProfile = User.FindFirst("Profile")?.Value;

        if (userProfile != "Adm")
        {
            return Unauthorized(); // Bloqueia usuários que não são Admin
        }

        return View();
    }

    [Authorize]
    public IActionResult Cliente()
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
            var viewHistorico = _context.V_HISTORICO_OCORRENCIA.Where(x => x.Ocorrencia == id).OrderBy(y => y.DataOcorrencia).ToList();
            var grupos = _context.GRUPO.Select(g => new SelectListItem { Value = g.Id.ToString(), Text = g.Descricao.ToString() }).ToList();
            // var servicos = _context.SERVICO.Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.Descricao.ToString() }).ToList();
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
            var status = _context.STATUS.Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.Descricao.ToString() }).ToList();

            var anexos = _context.OCORRENCIA_HISTORICO
                .Where(oh => oh.Ocorrencia == id && oh.Anexo != null) // Filtra pelo ID da ocorrência e verifica se há anexos
                .Join(_context.ANEXO,
                      oh => oh.Anexo,  // Chave externa na tabela OCORRENCIA_HISTORICO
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
        if (true)
        {
            return Json(new { success = true, message = "Ocorrência salva com sucesso!" });
        }
        else
        {
            return Json(new { success = false, message = "Erro ao salvar a ocorrência." });
        }
    }

    [Authorize, HttpGet]
    public async Task<IActionResult> DownloadAnexo(int anexoId, [FromServices] FtpService ftpService)
    {
        var anexo = await _context.ANEXO.FindAsync(anexoId);
        if (anexo == null)
            return NotFound("Anexo não encontrado.");

        var localPath = Path.Combine(Path.GetTempPath(), anexo.Nome);

        try
        {
            // Faz o download do arquivo do FTP
            await ftpService.DownloadFileAsync(anexo.Diretorio, localPath);

            // Retorna o arquivo para o cliente
            var fileBytes = await System.IO.File.ReadAllBytesAsync(localPath);
            return File(fileBytes, "application/octet-stream", anexo.Nome);
        }
        finally
        {
            // Remove o arquivo temporário
            if (System.IO.File.Exists(localPath))
                System.IO.File.Delete(localPath);
        }
    }

    [Authorize, HttpPost]
    public async Task<IActionResult> UploadAnexos(int ocorrenciaId, List<IFormFile> arquivos, [FromServices] FtpService ftpService)
    {
        if (arquivos == null || !arquivos.Any())
            return BadRequest("Nenhum arquivo enviado.");

        var anexosIds = new List<int>(); // Lista para armazenar os IDs dos anexos salvos

        foreach (var arquivo in arquivos)
        {
            if (arquivo.Length == 0)
                continue;

            var fileName = $"{Guid.NewGuid()}_{arquivo.FileName}";
            var localPath = Path.Combine(Path.GetTempPath(), fileName);

            try
            {
                // Salva temporariamente o arquivo no servidor
                using (var stream = new FileStream(localPath, FileMode.Create))
                {
                    await arquivo.CopyToAsync(stream);
                }

                // Faz upload para o FTP
                await ftpService.UploadFileAsync(localPath, fileName);

                // Salva no banco de dados
                var anexo = new Anexo
                {
                    Nome = arquivo.FileName,
                    Diretorio = fileName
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