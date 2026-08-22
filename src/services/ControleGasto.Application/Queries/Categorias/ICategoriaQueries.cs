using ControleGasto.Application.DTOs;

namespace ControleGasto.Application.Queries.Categorias
{
    public interface ICategoriaQueries
    {
        public Task<IEnumerable<CategoriaDto>> BuscarTodasCategorias();
        public Task<CategoriaDto?> BuscarCategoriasPorId(Guid idCatgoria);
    }
}
