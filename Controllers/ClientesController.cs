using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restaurante.Models;
using Restaurante.Services;

namespace Restaurante.Controllers;

[Authorize(Roles = "Admin")]
[Route("Clientes/[action]")]
public class ClientesController : Controller
{
    private readonly IClienteService _clientes;

    public ClientesController(IClienteService clientes) => _clientes = clientes;

    public async Task<IActionResult> Index(string? buscar)
    {
        ViewData["Buscar"] = buscar;
        return View(await _clientes.ListarAsync(buscar));
    }

    public IActionResult Create() => View(new Cliente());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Documento,Nombres,Apellidos,Telefono,Correo")] Cliente cliente)
    {
        if (await _clientes.ExisteDocumentoAsync(cliente.Documento))
            ModelState.AddModelError(nameof(cliente.Documento), "Ya existe un cliente con ese documento.");

        if (!ModelState.IsValid) return View(cliente);

        var resultado = await _clientes.CrearAsync(cliente);
        if (!resultado.Exito)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
            return View(cliente);
        }

        TempData["Ok"] = resultado.Mensaje;
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var cliente = await _clientes.ObtenerAsync(id);
        return cliente is null ? NotFound() : View(cliente);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id,
        [Bind("IdCliente,Documento,Nombres,Apellidos,Telefono,Correo")] Cliente cliente)
    {
        if (id != cliente.IdCliente) return NotFound();

        if (await _clientes.ExisteDocumentoAsync(cliente.Documento, cliente.IdCliente))
            ModelState.AddModelError(nameof(cliente.Documento), "Ya existe un cliente con ese documento.");

        if (!ModelState.IsValid) return View(cliente);

        var resultado = await _clientes.ActualizarAsync(cliente);
        if (!resultado.Exito)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
            return View(cliente);
        }

        TempData["Ok"] = resultado.Mensaje;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstado(int id)
    {
        var resultado = await _clientes.CambiarEstadoAsync(id);
        TempData[resultado.Exito ? "Ok" : "Error"] = resultado.Mensaje;
        return RedirectToAction(nameof(Index));
    }
}
