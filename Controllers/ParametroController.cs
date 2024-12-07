using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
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
    public IActionResult EditaGrupoServico(int id)
    {
        var userProfile = User.FindFirst("Profile")?.Value;

        if (userProfile != "Adm")
        {
            return Unauthorized(); // Bloqueia usuários que não são Admin
        }

        if (id == null)
        {
            return NotFound();
        }

        var grupoServico = _context.GRUPO_SERVICO.Find(id);
        if (grupoServico == null)
        {
            return NotFound();
        }

        return View(grupoServico);
    }

    [Authorize, HttpPost]
    public IActionResult SalvaGrupoServico(int id, ParametrosViewModel paramGrupoServico)
    {
        if (id != paramGrupoServico.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                var grupo = (from gs in _context.GRUPO_SERVICO
                             where gs.Id == paramGrupoServico.Id
                             select new Grupo
                             {
                                 Id = gs.IdGrupo,
                                 Descricao = paramGrupoServico.GrupoDescricao,
                                 Ativo = paramGrupoServico.GrupoAtivo
                             }).AsNoTracking().ToList();

                _context.Update(grupo);

                var servico = (from gs in _context.GRUPO_SERVICO
                               where gs.Id == paramGrupoServico.Id
                               select new Servico
                               {
                                   Id = gs.IdServico,
                                   Descricao = paramGrupoServico.ServicoDescricao,
                                   Ativo = paramGrupoServico.ServicoAtivo
                               }).AsNoTracking().ToList();

                _context.Update(servico);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Erro ao salvar alterações: " + ex.Message);
            }
        }

        return View(paramGrupoServico);
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public IActionResult AdicionaStatus(Status status)
    {
        if (ModelState.IsValid)
        {
            _context.STATUS.Add(status);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        return View(status);
    }

    [Authorize]
    public IActionResult EditaStatus(int id)
    {
        var userProfile = User.FindFirst("Profile")?.Value;

        if (userProfile != "Adm")
        {
            return Unauthorized(); // Bloqueia usuários que não são Admin
        }

        var status = _context.STATUS.Find(id);

        if (status == null)
        {
            return NotFound();
        }

        return View(status);
    }

    // POST: Edit/{id}
    [HttpPost, Authorize, ValidateAntiForgeryToken]
    public IActionResult SalvaStatus(int id, Status status)
    {
        if (id != status.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            _context.Update(status);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        return View(status);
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

    // Método para cadastrar um novo Grupo
    [HttpPost]
    public IActionResult CadastraGrupo(string descricaoGrupo)
    {
        if (string.IsNullOrEmpty(descricaoGrupo))
        {
            TempData["MensagemErro"] = "A descrição do grupo não pode estar vazia.";
        }
        else
        {
            var novoGrupo = new Grupo
            {
                Descricao = descricaoGrupo,
                Ativo = true
            };

            _context.GRUPO.Add(novoGrupo);
            _context.SaveChanges();

            TempData["MensagemSucesso"] = "Grupo cadastrado com sucesso.";
        }

        return RedirectToAction("AdicionaGrupoServico");
    }

    // Método para cadastrar um novo Serviço
    [HttpPost]
    public IActionResult CadastraServico(string descricaoServico)
    {
        if (string.IsNullOrEmpty(descricaoServico))
        {
            TempData["MensagemErro"] = "A descrição do serviço não pode estar vazia.";
        }
        else
        {
            var novoServico = new Servico
            {
                Descricao = descricaoServico,
                Ativo = true
            };

            _context.SERVICO.Add(novoServico);
            _context.SaveChanges();

            TempData["MensagemSucesso"] = "Serviço cadastrado com sucesso.";
        }

        return RedirectToAction("AdicionaGrupoServico");
    }

    // Método para amarrar Grupo e Serviço
    [HttpPost, Authorize]
    public IActionResult AmarraGrupoServico(int grupoId, int servicoId)
    {
        if (grupoId == 0 || servicoId == 0)
        {
            TempData["MensagemErro"] = "Selecione um grupo e um serviço válidos.";
        }
        else
        {
            var grupoServico = new GrupoServico
            {
                IdGrupo = grupoId,
                IdServico = servicoId
            };

            _context.GRUPO_SERVICO.Add(grupoServico);
            _context.SaveChanges();

            TempData["MensagemSucesso"] = "Grupo e serviço associados com sucesso.";
        }

        return RedirectToAction("AdicionaGrupoServico");
    }

    [Authorize]
    public IActionResult AdicionaGrupoServico()
    {
        ViewBag.Grupos = new SelectList(_context.GRUPO.Where(g => g.Ativo), "Id", "Descricao");
        ViewBag.Servicos = new SelectList(_context.SERVICO.Where(s => s.Ativo), "Id", "Descricao");

        return View();
    }

}
