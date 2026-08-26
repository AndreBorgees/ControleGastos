using ControleGasto.Application.DTOs;

namespace ControleGasto.Application.Queries.Gastos
{
    public interface IGastoQueries
    {
        Task<IEnumerable<GastoDto>> BuscarTodosGastosAsync();
        Task<GastoDto?> BuscarGastosPorIdAsync(Guid idGasto);
    }
}
