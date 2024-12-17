using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Http;
using ReparaTudo.Models;

namespace ReparaTudo.Controllers;

[AllowAnonymous]
public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    private ApplicationDbContext _context;

    public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult About()
    {
        return View();
    }

    public ActionResult PartialViewAction(string viewName)
    {
        // Aqui você pode passar um modelo para a partial view, se necessário
        return PartialView(viewName);
    }

    [HttpPost]
    public IActionResult SolicitaOrcamento(NovoOrcamentoViewModel model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                // Formata o CPF para remover caracteres especiais
                string cpfFormatado = Regex.Replace(model.cpf, @"\D", "");

                // Verifica se o cliente já existe no banco de dados
                var clienteExistente = _context.CLIENTE.FirstOrDefault(e => e.CPF == cpfFormatado);

                int idCliente;

                if (clienteExistente == null)
                {
                    var cliente = new Cliente
                    {
                        Nome = model.nome,
                        CPF = cpfFormatado,
                        Telefone = model.telefone,
                        Celular = model.celular,
                        Email = model.email,
                        DataCriacao = DateTime.Now,
                        Ativo = true
                    };

                    _context.CLIENTE.Add(cliente);
                    _context.SaveChanges();

                    idCliente = cliente.Id;
                }
                else
                    idCliente = clienteExistente.Id;

                // Formata o CEP para remover caracteres especiais
                string cepFormatado = Regex.Replace(model.cep, @"\D", "");

                // Verifica se o endereço atrelhado ao cliente já existe no banco de dados
                // var enderecoExistente = _context.ENDERECO.
                //     Join(_context.ENDERECO_CLIENTE,
                //     e => e.Id,
                //     ec => ec.IdCliente,
                //     (e, ec) => new { Endereco = e, EnderecoCliente = ec }).
                //     Where(result => result.EnderecoCliente.IdCliente == idCliente && result.Endereco.CEP == cepFormatado && result.Endereco.Numero == model.numero).
                //     Select(result => new { result.EnderecoCliente.Id }).
                //     FirstOrDefault();

                var enderecoExistente = (from e in _context.ENDERECO
                                         join ec in _context.ENDERECO_CLIENTE on e.Id equals ec.IdEndereco
                                         join c in _context.CLIENTE on ec.IdCliente equals c.Id
                                         where e.CEP == cepFormatado && c.Id == idCliente
                                         select new
                                         {
                                             ec.Id
                                         }).FirstOrDefault();

                int idEnderecoCliente;

                if (enderecoExistente == null)
                {
                    var endereco = new Endereco
                    {
                        CEP = cepFormatado,
                        Estado = model.estado,
                        Cidade = model.cidade,
                        Logradouro = model.logradouro,
                        Complemento = model.complemento,
                        Bairro = model.bairro,
                        Numero = model.numero,
                        DataCriacao = DateTime.Now,
                        Ativo = true
                    };

                    _context.ENDERECO.Add(endereco);
                    _context.SaveChanges();

                    int idEndereco = endereco.Id;

                    var enderecoCliente = new EnderecoCliente
                    {
                        IdCliente = idCliente,
                        IdEndereco = idEndereco
                    };

                    _context.ENDERECO_CLIENTE.Add(enderecoCliente);
                    _context.SaveChanges();

                    idEnderecoCliente = enderecoCliente.Id;
                }
                else
                    idEnderecoCliente = enderecoExistente.Id;

                var ocorrencia = new Ocorrencia
                {
                    IdStatus = 1,
                    IdEnderecoCliente = idEnderecoCliente,
                    DataCriacao = DateTime.Now
                };

                _context.OCORRENCIA.Add(ocorrencia);
                _context.SaveChanges();

                int idOcorrencia = ocorrencia.Id;

                var historico = new Historico
                {
                    Descricao = model.descricao,
                    DataCriacao = DateTime.Now
                };

                _context.HISTORICO.Add(historico);
                _context.SaveChanges();

                int idHistorico = historico.Id;

                var ocorrenciaHistorico = new OcorrenciaHistorico
                {
                    Historico = idHistorico,
                    Ocorrencia = idOcorrencia
                };

                _context.OCORRENCIA_HISTORICO.Add(ocorrenciaHistorico);
                _context.SaveChanges();

                TempData["SuccessMessage"] = "Orçamento solicitado com sucesso! Em breve nossos técnicos entrarão em contato.";

                // Processamento bem-sucedido
                // return Json(new
                // {
                //     success = true,
                //     message = "Orçamento solicitado com sucesso! Em breve nossos técnicos entrarão em contato."
                // });

                return View("Index");
            }
            catch (Exception ex)
            {
                var erro = new Log
                {
                    Codigo = "",
                    Descricao = ex.Message,
                    Tipo = 2,
                    Url = "Home/SolicitaOrcamento"
                };

                _context.SalvaLog(erro);

                TempData["ErrorMessage"] = "Ocorreu um erro ao salvar suas informações, verifique os campos preenchidos e tente novamente. \nCaso o erro persista, entre em contato conosco.";

                // return Json(new
                // {
                //     success = false,
                //     message = "Ocorreu um erro ao salvar suas informações, verifique os campos preenchidos e tente novamente. \nCaso o erro persista, entre em contato conosco."
                // });

                return PartialView("_SolicitaOrcamento", model);
            }
        }
        else
        {
            TempData["ErrorMessage"] = "Ocorreu um erro ao salvar suas informações, verifique os campos preenchidos e tente novamente. \nCaso o erro persista, entre em contato conosco.";

            // return Json(new
            // {
            //     success = false,
            //     message = "Ocorreu um erro ao salvar suas informações, verifique os campos preenchidos e tente novamente. \nCaso o erro persista, entre em contato conosco."
            // });

            return View("_SolicitaOrcamento", model);
        }
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
