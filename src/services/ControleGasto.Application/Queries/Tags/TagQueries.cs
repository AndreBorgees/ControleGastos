using ControleGasto.Application.DTOs;
using ControleGasto.Domain.Entities.Tags;

namespace ControleGasto.Application.Queries.Tags
{
    public sealed class TagQueries : ITagQueries
    {
        private readonly ITagRepository _tagRepository;

        public TagQueries(ITagRepository tagRepository)
        {
            _tagRepository = tagRepository;
        }

        public async Task<BuscarTagDto?> BuscarTagPorId(Guid idTag)
        {
            var tag = await _tagRepository.BuscarPorId(idTag);

            if (tag is null) return null;

            return new BuscarTagDto
            {
                IdTag = tag.Id,
                Nome = tag.Nome
            };
        }

        public async Task<IEnumerable<BuscarTagDto?>> BuscarTodasTag()
        {
            var tag = await _tagRepository.BuscarTodos();

            if (tag is null) return null;

            return tag.Select(t => new BuscarTagDto
            {
                IdTag = t.Id,
                Nome = t.Nome
            });
        }
    }
}
