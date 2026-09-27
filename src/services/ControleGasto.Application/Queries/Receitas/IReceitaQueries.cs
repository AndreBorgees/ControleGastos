using ControleGasto.Application.DTOs;

namespace ControleGasto.Application.Queries.Receitas
{
    public interface IReceitaQueries
    {
        Task<IEnumerable<ReceitaDto>> BuscarTodasReceitasAsync();
        Task<ReceitaDto?> BuscarReceitaPorIdAsync(Guid idReceita);
    }
}
