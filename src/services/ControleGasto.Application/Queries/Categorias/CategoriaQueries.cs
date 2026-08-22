using ControleGasto.Application.DTOs;
using ControleGasto.Domain.Entities.Categorias;

namespace ControleGasto.Application.Queries.Categorias
{
    public sealed class CategoriaQueries : ICategoriaQueries
    {
        private readonly ICategoriaRepository _categoriaRepository;

        public CategoriaQueries(ICategoriaRepository categoriaRepository)
        {
            _categoriaRepository = categoriaRepository;
        }

        public async Task<CategoriaDto?> BuscarCategoriasPorId(Guid idCatgoria)
        {
            var categoria = await _categoriaRepository.BuscarPorId(idCatgoria);

            if (categoria is null) return null;

            var categegoria = new CategoriaDto
            {
                Id = categoria.Id,
                Nome = categoria.Nome,
                Cor = categoria.Cor
            };

            return categegoria;
        }

        public async Task<IEnumerable<CategoriaDto>> BuscarTodasCategorias()
        {
            var categorias = await _categoriaRepository.BuscarTodos();

            if (!categorias.Any()) return Enumerable.Empty<CategoriaDto>();

            return categorias.Select(c => new CategoriaDto
            {
                Id = c.Id,
                Nome = c.Nome,
                Cor = c.Cor
            });
        }
    }
}
