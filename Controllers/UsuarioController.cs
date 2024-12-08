using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ReparaTudo.Controllers;

public class UsuarioController : Controller
{
    private ApplicationDbContext _context;

    public UsuarioController(ApplicationDbContext context)
    {
        _context = context;
    }

    [Authorize]
    public IActionResult ListaUsuario()
    {
        var userProfile = User.FindFirst("Profile")?.Value;

        if (userProfile != "Adm")
        {
            return Unauthorized(); // Bloqueia usuários que não são Admin
        }

        var usuarios = _context.USUARIO.Select(u => new UsuarioGridViewModel
        {
            Id = u.Id,
            Login = u.Login,
            Nome = u.Nome,
            Email = u.Email,
            Telefone = u.Telefone,
            Perfis = _context.USUARIO_PERFIL
            .Where(up => up.IdUsuario == u.Id)
            .Join(_context.PERFIL, up => up.IdPerfil, p => p.Id, (up, p) => p.Descricao)
            .ToList()
        }).ToList();

        return View(usuarios);
    }

    [Authorize]
    public IActionResult AdicionaUsuario()
    {
        var userProfile = User.FindFirst("Profile")?.Value;

        if (userProfile != "Adm")
        {
            return Unauthorized(); // Bloqueia usuários que não são Admin
        }

        ViewBag.Perfis = _context.PERFIL.ToList();

        return View();
    }

    [Authorize]
    public IActionResult EditaUsuario(int? id)
    {
        var userProfile = User.FindFirst("Profile")?.Value;

        if (userProfile != "Adm")
        {
            return Unauthorized(); // Bloqueia usuários que não são Admin
        }

        if (id == null) return NotFound();

        var usuario = _context.USUARIO.Find(id);
        if (usuario == null) return NotFound();

        var usuarioViewModel = new UsuarioViewModel
        {
            Id = usuario.Id,
            Login = usuario.Login,
            Email = usuario.Email,
            Nome = usuario.Nome,
            Telefone = usuario.Telefone,
            DataCriacao = usuario.DataCriacao,
            SelectedPerfilIds = _context.USUARIO_PERFIL.Where(up => up.IdUsuario == usuario.Id).Select(up => up.IdPerfil).ToList()
        };

        ViewBag.Perfis = _context.PERFIL.ToList();
        return View(usuarioViewModel);
    }

    [HttpPost, Authorize]
    public IActionResult AdicionaUsuario(UsuarioViewModel usuarioViewModel)
    {
        if (ModelState.IsValid)
        {
            var usuario = new Usuario
            {
                Login = usuarioViewModel.Login,
                Senha = BCrypt.Net.BCrypt.HashPassword(usuarioViewModel.Senha),
                Email = usuarioViewModel.Email,
                Nome = usuarioViewModel.Nome,
                Telefone = usuarioViewModel.Telefone,
                DataCriacao = DateTime.Now
            };

            _context.USUARIO.Add(usuario);
            _context.SaveChanges();

            foreach (var perfilId in usuarioViewModel.SelectedPerfilIds)
            {
                _context.USUARIO_PERFIL.Add(new UsuarioPerfil { IdUsuario = usuario.Id, IdPerfil = perfilId });
            }

            _context.SaveChanges();
            return RedirectToAction(nameof(ListaUsuario));
        }

        ViewBag.Perfis = _context.PERFIL.ToList();
        return View(usuarioViewModel);
    }


    [HttpPost, Authorize]
    public IActionResult EditaUsuario(int id, UsuarioViewModel usuarioViewModel)
    {
        if (id != usuarioViewModel.Id) return NotFound();

        if (ModelState.IsValid)
        {
            var usuario = _context.USUARIO.Find(id);
            if (usuario == null) return NotFound();

            usuario.Nome = usuarioViewModel.Nome;
            usuario.Telefone = usuarioViewModel.Telefone;
            usuario.Email = usuarioViewModel.Email;

            // Atualiza a senha apenas se uma nova for informada
            if (!string.IsNullOrEmpty(usuarioViewModel.Senha))
            {
                usuario.Senha = BCrypt.Net.BCrypt.HashPassword(usuarioViewModel.Senha);
            }

            _context.SaveChanges();

            // Atualiza os perfis associados
            var existingPerfis = _context.USUARIO_PERFIL.Where(up => up.IdUsuario == id);
            _context.USUARIO_PERFIL.RemoveRange(existingPerfis);

            foreach (var perfilId in usuarioViewModel.SelectedPerfilIds)
            {
                _context.USUARIO_PERFIL.Add(new UsuarioPerfil { IdUsuario = id, IdPerfil = perfilId });
            }

            _context.SaveChanges();
            return RedirectToAction(nameof(ListaUsuario));
        }

        ViewBag.Perfis = _context.PERFIL.ToList();
        return View(usuarioViewModel);
    }
}
