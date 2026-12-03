using Restaurante.Models;

namespace Restaurante.Services;

public interface IClienteService
{
    Task<List<Cliente>> ListarAsync(string? buscar);
    Task<Cliente?> ObtenerAsync(int id);
    Task<bool> ExisteDocumentoAsync(string documento, int? excluirId = null);
    Task<ResultadoOperacion> CrearAsync(Cliente cliente);
    Task<ResultadoOperacion> ActualizarAsync(Cliente cliente);
    Task<ResultadoOperacion> CambiarEstadoAsync(int id);
}
