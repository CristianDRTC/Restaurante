using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Restaurante.Data;
using Restaurante.Models;
using Restaurante.Services;

namespace Restaurante.Controllers;

public class HomeController : Controller
{
    private readonly RestauranteContext _context;

    public HomeController(RestauranteContext context)
    {
        _context = context;
    }

    // Vista de Usuario: identidad del restaurante, carta y reserva de mesas.
    public async Task<IActionResult> Index()
    {
        await DatosIniciales.AsegurarDatosBasicosAsync(_context);

        return View(await CargarModeloAsync(new ReservaViewModel()));
    }

    private async Task<RestaurantePanelViewModel> CargarModeloAsync(ReservaViewModel reserva)
    {
        var mesas = await _context.Mesas
            .FromSqlRaw("EXEC dbo.sp_Mesas_Listar")
            .AsNoTracking()
            .ToListAsync();

        var categorias = await _context.Categorias
            .FromSqlRaw("EXEC dbo.sp_Categorias_Listar")
            .AsNoTracking()
            .ToListAsync();

        var productos = await _context.Productos
            .FromSqlRaw("EXEC dbo.sp_Productos_Listar")
            .AsNoTracking()
            .ToListAsync();

        return new RestaurantePanelViewModel
        {
            Mesas = mesas,
            Categorias = categorias,
            Productos = productos,
            Reserva = reserva,
            EstaAbierto = HorarioRestaurante.EstaAbierto()
        };
    }

    // Permite al usuario reservar una mesa disponible.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReservarMesa(ReservaViewModel reserva)
    {
        if (!ModelState.IsValid)
            return View("Index", await CargarModeloAsync(reserva));

        var resultado = await _context.ResultadosOperacion
            .FromSqlRaw(
                "EXEC dbo.sp_Reservas_Crear @IdMesa = {0}, @Documento = {1}, @Nombres = {2}, @Apellidos = {3}, @Telefono = {4}, @Correo = {5}, @Fecha = {6}, @Hora = {7}, @Personas = {8}, @Nota = {9}",
                reserva.IdMesa,
                reserva.Documento,
                reserva.Nombres,
                reserva.Apellidos,
                reserva.Telefono,
                reserva.Correo ?? string.Empty,
                reserva.Fecha,
                reserva.Hora,
                reserva.Personas,
                reserva.Nota ?? string.Empty)
            .ToListAsync();

        var operacion = resultado.FirstOrDefault();

        if (operacion is null || !operacion.Exito)
        {
            ModelState.AddModelError(string.Empty, operacion?.Mensaje ?? "No se pudo reservar la mesa.");
            return View("Index", await CargarModeloAsync(reserva));
        }

        TempData["Ok"] = operacion.Mensaje;
        return RedirectToAction(nameof(Index));
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
