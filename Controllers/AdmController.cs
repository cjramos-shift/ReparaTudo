using System.Security.Claims;
using AspNetCoreGeneratedDocument;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReparaTudo.Models;

namespace ReparaTudo.Controllers;

public class AdmController : Controller
{
    private ApplicationDbContext _context;

    public AdmController(ApplicationDbContext context)
    {
        _context = context;
    }

    [Authorize]
    public IActionResult Default()
    {
        // var ocorrencias = _context.OCORRENCIA_HISTORICO
        // .Include(o => o.OcorrenciaNavigation)
        // .Include(o => o.HistoricoNavigation)
        // .ToList();

        var ocorrencias = (from oh in _context.OCORRENCIA_HISTORICO
                           join o in _context.OCORRENCIA on oh.Ocorrencia equals o.Id // Ou a coluna correspondente
                           join s in _context.STATUS on o.IdStatus equals s.Id
                           join h in _context.HISTORICO on oh.Historico equals h.Id
                           join ec in _context.ENDERECO_CLIENTE on o.IdEnderecoCliente equals ec.Id
                           join c in _context.CLIENTE on ec.IdCliente equals c.Id
                           where o.DataCriacao >= DateTime.Now.AddDays(-30)
                           orderby o.DataCriacao descending
                           select new OcorrenciaViewModel
                           {
                               OcorrenciaId = o.Id,
                               HistoricoId = h.Id,
                               Status = s.Descricao,
                               Responsavel = o.IdResponsavel,
                               Cliente = c.Nome,
                               HistoricoDescricao = h.Descricao,
                           }).ToList();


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
                ModelState.AddModelError(string.Empty, "Usuário contém erros no seu cadastro!");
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