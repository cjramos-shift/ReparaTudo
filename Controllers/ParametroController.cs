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

public class ParametroController : Controller
{
    private ApplicationDbContext _context;

    public ParametroController(ApplicationDbContext context)
    {
        _context = context;
    }

    [Authorize]
    public IActionResult EditaParametro(int id)
    {
        var userProfile = User.FindFirst("Profile")?.Value;

        if (userProfile != "Adm")
        {
            return Unauthorized(); // Bloqueia usuários que não são Admin
        }

        return View();
    }

    [Authorize]
    public IActionResult EditaStatus(int id)
    {
        var userProfile = User.FindFirst("Profile")?.Value;

        if (userProfile != "Adm")
        {
            return Unauthorized(); // Bloqueia usuários que não são Admin
        }

        return View();
    }

    [Authorize]
    public async Task<IActionResult> ListaParametros()
    {
        var grupoServicos = await (from gs in _context.GRUPO_SERVICO
                                   join g in _context.GRUPO on gs.IdGrupo equals g.Id
                                   join s in _context.SERVICO on gs.IdServico equals s.Id
                                   select new ParametrosViewModel
                                   {
                                       Id = gs.Id,
                                       GrupoDescricao = g.Descricao,
                                       ServicoDescricao = s.Descricao,
                                       GrupoAtivo = g.Ativo,
                                       ServicoAtivo = s.Ativo,
                                   })
                                   .AsNoTracking()
                                   .ToListAsync();

        ViewBag.Status = await _context.STATUS.AsNoTracking().ToListAsync();

        return View(grupoServicos);
    }


    public IActionResult AdicionarGrupoServico()
    {
        return View(); // View para adicionar grupo/serviço
    }

    public IActionResult AdicionarStatus()
    {
        return View(); // View para adicionar status
    }

}
