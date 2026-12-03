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
    private readonly IConfiguration _config;
    private readonly PasswordHasher<Usuario> _hasher = new();

    public CuentaController(RestauranteContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    // Código que se pide para crear una cuenta de administrador.
    // Se puede cambiar en appsettings.json -> Admin:ClaveRegistro.
    private string ClaveAdmin => _config["Admin:ClaveRegistro"] ?? "Admin2026";

    // GET: /Cuenta/Login
    [AllowAnonymous]
    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated == true)
            return User.IsInRole("Admin")
                ? RedirectToAction("Index", "Admin")
                : RedirectToAction("Index", "Home");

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

        // El procedimiento almacenado busca el usuario por su nombre.
        var usuarios = await _context.Usuarios
            .FromSqlRaw("EXEC dbo.sp_Usuarios_ObtenerPorNombre @NombreUsuario = {0}", nombre)
            .AsNoTracking()
            .ToListAsync();

        var usuario = usuarios.FirstOrDefault();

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

        // Guardamos los datos básicos del usuario en la cookie de sesión.
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
            new(ClaimTypes.Name, usuario.NombreUsuario),
            new(ClaimTypes.Role, usuario.Rol)
        };

        var identidad = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identidad);

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

        return usuario.Rol == "Admin"
            ? RedirectToAction("Index", "Admin")
            : RedirectToAction("Index", "Home");
    }

    // GET: /Cuenta/Registro
    [AllowAnonymous]
    public IActionResult Registro()
    {
        if (User.Identity?.IsAuthenticated == true)
            return User.IsInRole("Admin")
                ? RedirectToAction("Index", "Admin")
                : RedirectToAction("Index", "Home");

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

        // 1. Verificamos si el nombre de usuario ya existe (procedimiento almacenado).
        var existe = await _context.ResultadosExiste
            .FromSqlRaw("EXEC dbo.sp_Usuarios_Existe @NombreUsuario = {0}", nombre)
            .ToListAsync();

        if (existe.FirstOrDefault()?.Existe == true)
        {
            ModelState.AddModelError(nameof(model.NombreUsuario), "Ese nombre de usuario ya está en uso.");
            return View(model);
        }

        var rolPermitido = model.Rol == "Admin" ? "Admin" : "Usuario";

        // 2. Verificación especial para crear una cuenta de administrador.
        if (rolPermitido == "Admin")
        {
            if (model.CodigoAdmin != ClaveAdmin)
            {
                ModelState.AddModelError(nameof(model.CodigoAdmin), "El código de administrador es incorrecto.");
                return View(model);
            }

            if (model.Clave.Length < 8 ||
                !model.Clave.Any(char.IsUpper) ||
                !model.Clave.Any(char.IsDigit))
            {
                ModelState.AddModelError(nameof(model.Clave),
                    "Para ser administrador, la contraseña debe tener al menos 8 caracteres, una mayúscula y un número.");
                return View(model);
            }
        }

        var nuevoUsuario = new Usuario
        {
            NombreUsuario = nombre,
            Rol = rolPermitido,
            Activo = true
        };

        // Encriptamos la contraseña antes de guardarla.
        nuevoUsuario.Clave = _hasher.HashPassword(nuevoUsuario, model.Clave);

        // 3. Creamos el usuario con el procedimiento almacenado.
        var resultado = await _context.ResultadosOperacion
            .FromSqlRaw("EXEC dbo.sp_Usuarios_Crear @NombreUsuario = {0}, @Clave = {1}, @Rol = {2}",
                nombre, nuevoUsuario.Clave, rolPermitido)
            .ToListAsync();

        var operacion = resultado.FirstOrDefault();
        if (operacion is null || !operacion.Exito)
        {
            ModelState.AddModelError(string.Empty, operacion?.Mensaje ?? "No se pudo crear la cuenta.");
            return View(model);
        }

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
