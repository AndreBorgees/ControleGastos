using ControleGasto.Application.DTOs;

namespace ControleGasto.Application.Queries.Tags
{
    public interface ITagQueries
    {
        Task<BuscarTagDto?> BuscarTagPorId(Guid idTag);
        Task<IEnumerable<BuscarTagDto?>> BuscarTodasTag();
    }
}
