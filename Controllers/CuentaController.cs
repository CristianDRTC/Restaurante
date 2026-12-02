using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Restaurante.Data;
using Restaurante.Models;

namespace Restaurante.Controllers;

public class CuentaController : Controller
{
    private readonly RestauranteContext _context;
    private readonly PasswordHasher<Usuario> _hasher = new();

    public CuentaController(RestauranteContext context)
    {
        _context = context;
    }

    // GET: /Cuenta/Login
    [AllowAnonymous]
    public IActionResult Login()
    {
        // Si ya inició sesión, lo enviamos al inicio
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");

        return View(new LoginViewModel());
    }

    // POST: /Cuenta/Login
    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var nombre = model.NombreUsuario.Trim();
        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.NombreUsuario == nombre);

        if (usuario is null || !usuario.Activo)
        {
            ModelState.AddModelError(string.Empty, "Usuario o contraseña incorrectos.");
            return View(model);
        }

        var resultado = _hasher.VerifyHashedPassword(usuario, usuario.Clave, model.Clave);
        if (resultado == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError(string.Empty, "Usuario o contraseña incorrectos.");
            return View(model);
        }

        // Guardamos los datos básicos del usuario en la cookie de sesión
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
            new(ClaimTypes.Name, usuario.NombreUsuario),
            new(ClaimTypes.Role, usuario.Rol)
        };

        var identidad = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identidad);

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

        return RedirectToAction("Index", "Home");
    }

    // GET: /Cuenta/Registro
    [AllowAnonymous]
    public IActionResult Registro()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");

        return View(new RegistroViewModel());
    }

    // POST: /Cuenta/Registro
    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Registro(RegistroViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var nombre = model.NombreUsuario.Trim();
        var yaExiste = await _context.Usuarios.AnyAsync(u => u.NombreUsuario == nombre);
        if (yaExiste)
        {
            ModelState.AddModelError(nameof(model.NombreUsuario), "Ese nombre de usuario ya está en uso.");
            return View(model);
        }

        var nuevoUsuario = new Usuario
        {
            NombreUsuario = nombre,
            Rol = "Usuario",
            Activo = true
        };

        // Encriptamos la contraseña antes de guardarla en la base de datos
        nuevoUsuario.Clave = _hasher.HashPassword(nuevoUsuario, model.Clave);

        _context.Usuarios.Add(nuevoUsuario);
        await _context.SaveChangesAsync();

        TempData["Ok"] = "Cuenta creada correctamente. Ahora puedes iniciar sesión.";
        return RedirectToAction(nameof(Login));
    }

    // POST: /Cuenta/CerrarSesion
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CerrarSesion()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        TempData["Ok"] = "Sesión cerrada correctamente.";
        return RedirectToAction(nameof(Login));
    }
}
