using Restaurante.Data;
using Restaurante.Models;
using Microsoft.EntityFrameworkCore;

namespace Restaurante.Services;

public class ClienteService : IClienteService
{
    private readonly RestauranteContext _db;

    public ClienteService(RestauranteContext db) => _db = db;

    public async Task<List<Cliente>> ListarAsync(string? buscar)
    {
        // El procedimiento almacenado filtra por documento o nombre.
        return await _db.Clientes
            .FromSqlRaw("EXEC dbo.sp_Clientes_Listar @Buscar = {0}", buscar ?? string.Empty)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Cliente?> ObtenerAsync(int id)
    {
        var clientes = await _db.Clientes
            .FromSqlRaw("EXEC dbo.sp_Clientes_Obtener @IdCliente = {0}", id)
            .AsNoTracking()
            .ToListAsync();

        return clientes.FirstOrDefault();
    }

    public async Task<bool> ExisteDocumentoAsync(string documento, int? excluirId = null)
    {
        var resultados = await _db.ResultadosExiste
            .FromSqlRaw("EXEC dbo.sp_Clientes_ExisteDocumento @Documento = {0}, @ExcluirId = {1}",
                documento, excluirId ?? 0)
            .ToListAsync();

        return resultados.FirstOrDefault()?.Existe == true;
    }

    public async Task<ResultadoOperacion> CrearAsync(Cliente cliente)
    {
        cliente.Activo = true;

        return await EjecutarOperacionAsync(
            "EXEC dbo.sp_Clientes_Crear @Documento = {0}, @Nombres = {1}, @Apellidos = {2}, @Telefono = {3}, @Correo = {4}",
            cliente.Documento,
            cliente.Nombres,
            cliente.Apellidos,
            cliente.Telefono ?? string.Empty,
            cliente.Correo ?? string.Empty);
    }

    public async Task<ResultadoOperacion> ActualizarAsync(Cliente cliente)
    {
        return await EjecutarOperacionAsync(
            "EXEC dbo.sp_Clientes_Actualizar @IdCliente = {0}, @Documento = {1}, @Nombres = {2}, @Apellidos = {3}, @Telefono = {4}, @Correo = {5}",
            cliente.IdCliente,
            cliente.Documento,
            cliente.Nombres,
            cliente.Apellidos,
            cliente.Telefono ?? string.Empty,
            cliente.Correo ?? string.Empty);
    }

    public async Task<ResultadoOperacion> CambiarEstadoAsync(int id)
    {
        return await EjecutarOperacionAsync(
            "EXEC dbo.sp_Clientes_CambiarEstado @IdCliente = {0}", id);
    }

    // Método auxiliar para no repetir el mismo código en Crear, Actualizar y CambiarEstado.
    private async Task<ResultadoOperacion> EjecutarOperacionAsync(string sql, params object[] parametros)
    {
        var resultados = await _db.ResultadosOperacion
            .FromSqlRaw(sql, parametros)
            .ToListAsync();

        return resultados.FirstOrDefault()
               ?? new ResultadoOperacion { Exito = false, Mensaje = "No se pudo completar la operación." };
    }
}
