using System.Diagnostics;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
            var cliente = new Cliente
            {
                Nome = model.nome,
                CPF = Regex.Replace(model.cpf, @"\D", ""),
                Telefone = model.telefone,
                Celular = model.celular,
                Email = model.email
            };

            _context.CLIENTE.Add(cliente);
            _context.SaveChanges();

            int idCliente = cliente.Id;

            var endereco = new Endereco
            {
                CEP = Regex.Replace(model.cep, @"\D", ""),
                Estado = model.estado,
                Cidade = model.cidade,
                Logradouro = model.logradouro,
                Complemento = model.complemento,
                Bairro = model.bairro,
                Numero = model.numero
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

            int idEnderecoCliente = enderecoCliente.Id;

            var ocorrencia = new Ocorrencia
            {
                IdStatus = 1,
                IdEnderecoCliente = idEnderecoCliente
            };

            _context.OCORRENCIA.Add(ocorrencia);
            _context.SaveChanges();

            int idOcorrencia = ocorrencia.Id;

            var historico = new Historico
            {
                Descricao = model.descricao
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

            return View("Orçamento solicitado com sucesso! Em breve nossos técnicos entrarão em contato.");
        }
        else
        {
            return View("Ocorreu um erro ao salvar suas informações, verifique os campos preenchidos e tente novamente. \nCaso o erro persista, entre em contato conosco.");
        }
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
