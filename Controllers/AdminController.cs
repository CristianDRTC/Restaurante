using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Restaurante.Data;
using Restaurante.Models;
using Restaurante.Services;

namespace Restaurante.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly RestauranteContext _context;

    public AdminController(RestauranteContext context)
    {
        _context = context;
    }

    // Vista de Administrador: mesas, usuarios y resumen del restaurante.
    public async Task<IActionResult> Index()
    {
        await DatosIniciales.AsegurarDatosBasicosAsync(_context);

        var mesas = await _context.Mesas
            .FromSqlRaw("EXEC dbo.sp_Mesas_Listar")
            .AsNoTracking()
            .ToListAsync();

        var usuarios = await _context.UsuariosResumen
            .FromSqlRaw("EXEC dbo.sp_Usuarios_Listar")
            .ToListAsync();

        var conteo = await _context.ResultadosConteo
            .FromSqlRaw("EXEC dbo.sp_Clientes_Contar")
            .ToListAsync();

        var reservas = await _context.Reservas
            .Include(reserva => reserva.Mesa)
            .AsNoTracking()
            .OrderBy(reserva => reserva.Fecha)
            .ThenBy(reserva => reserva.Hora)
            .ToListAsync();

        var modelo = new RestaurantePanelViewModel
        {
            Mesas = mesas,
            Reservas = reservas,
            Usuarios = usuarios,
            TotalClientes = conteo.FirstOrDefault()?.Total ?? 0,
            EstaAbierto = HorarioRestaurante.EstaAbierto()
        };

        return View(modelo);
    }

    // Confirma la reserva y registra al cliente en el sistema.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstadoReserva(int idReserva, string estado)
    {
        if (estado is not ("Pendiente" or "Confirmada" or "Completada" or "Cancelada"))
            return BadRequest();

        await using var transaccion = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);

        var reserva = await _context.Reservas
            .SingleOrDefaultAsync(item => item.IdReserva == idReserva);

        if (reserva is null)
        {
            TempData["Error"] = "No se encontró la reserva.";
            return RedirectToAction(nameof(Index));
        }

        if (reserva.Estado is "Completada" or "Cancelada" && reserva.Estado != estado)
        {
            TempData["Error"] = "Una reserva completada o cancelada ya no se puede modificar.";
            return RedirectToAction(nameof(Index));
        }

        if (estado is "Confirmada" or "Completada" && reserva.IdCliente is null)
        {
            if (string.IsNullOrWhiteSpace(reserva.Documento)
                || string.IsNullOrWhiteSpace(reserva.Nombres)
                || string.IsNullOrWhiteSpace(reserva.Apellidos))
            {
                TempData["Error"] = "Esta reserva antigua no tiene documento y nombre completos. No se puede registrar como cliente.";
                return RedirectToAction(nameof(Index));
            }

            var cliente = await _context.Clientes
                .SingleOrDefaultAsync(item => item.Documento == reserva.Documento);

            if (cliente is null)
            {
                cliente = new Cliente
                {
                    Documento = reserva.Documento,
                    Nombres = reserva.Nombres,
                    Apellidos = reserva.Apellidos,
                    Telefono = reserva.Telefono,
                    Correo = reserva.Correo,
                    FechaRegistro = DateTime.Now,
                    Activo = true
                };

                _context.Clientes.Add(cliente);
                await _context.SaveChangesAsync();
            }

            reserva.IdCliente = cliente.IdCliente;
        }

        reserva.Estado = estado;
        await _context.SaveChangesAsync();
        await transaccion.CommitAsync();

        TempData["Ok"] = estado is "Confirmada" or "Completada"
            ? "Reserva confirmada y cliente registrado."
            : "Estado de la reserva actualizado.";
        return RedirectToAction(nameof(Index));
    }

    // Cambia el estado de una mesa: Disponible, Reservada u Ocupada.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstadoMesa(int idMesa, string estado)
    {
        if (estado is not ("Disponible" or "Reservada" or "Ocupada"))
            return BadRequest();

        var resultado = await _context.ResultadosOperacion
            .FromSqlRaw("EXEC dbo.sp_Mesas_CambiarEstado @IdMesa = {0}, @Estado = {1}", idMesa, estado)
            .ToListAsync();

        GuardarMensaje(resultado.FirstOrDefault(), "No se pudo actualizar la mesa.");
        return RedirectToAction(nameof(Index));
    }

    // Agrega una mesa nueva al restaurante.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearMesa(int numero, int capacidad)
    {
        var resultado = await _context.ResultadosOperacion
            .FromSqlRaw("EXEC dbo.sp_Mesas_Crear @Numero = {0}, @Capacidad = {1}", numero, capacidad)
            .ToListAsync();

        GuardarMensaje(resultado.FirstOrDefault(), "No se pudo crear la mesa.");
        return RedirectToAction(nameof(Index));
    }

    // Activa o desactiva un usuario (sin permitir desactivarse a sí mismo).
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstadoUsuario(int idUsuario)
    {
        var miId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (miId == idUsuario.ToString())
        {
            TempData["Error"] = "No puedes desactivar tu propia cuenta.";
            return RedirectToAction(nameof(Index));
        }

        var resultado = await _context.ResultadosOperacion
            .FromSqlRaw("EXEC dbo.sp_Usuarios_CambiarEstado @IdUsuario = {0}", idUsuario)
            .ToListAsync();

        GuardarMensaje(resultado.FirstOrDefault(), "No se pudo actualizar el usuario.");
        return RedirectToAction(nameof(Index));
    }

    // Cambia el rol de un usuario entre Admin y Usuario.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarRolUsuario(int idUsuario, string rol)
    {
        if (rol is not ("Admin" or "Usuario"))
            return BadRequest();

        var miId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (miId == idUsuario.ToString())
        {
            TempData["Error"] = "No puedes cambiar tu propio rol mientras estás conectado.";
            return RedirectToAction(nameof(Index));
        }

        var resultado = await _context.ResultadosOperacion
            .FromSqlRaw("EXEC dbo.sp_Usuarios_CambiarRol @IdUsuario = {0}, @Rol = {1}", idUsuario, rol)
            .ToListAsync();

        GuardarMensaje(resultado.FirstOrDefault(), "No se pudo cambiar el rol.");
        return RedirectToAction(nameof(Index));
    }

    // Método pequeño para no repetir el mismo if en todas las acciones.
    private void GuardarMensaje(ResultadoOperacion? operacion, string mensajePorDefecto)
    {
        if (operacion is null || !operacion.Exito)
            TempData["Error"] = operacion?.Mensaje ?? mensajePorDefecto;
        else
            TempData["Ok"] = operacion.Mensaje;
    }
}
