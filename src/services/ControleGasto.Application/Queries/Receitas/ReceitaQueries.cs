using ControleGasto.Application.DTOs;
using ControleGasto.Domain.Entities.Receitas;

namespace ControleGasto.Application.Queries.Receitas
{
    public sealed class ReceitaQueries : IReceitaQueries
    {
        private readonly IReceitaRepository _receitaRepository;

        public ReceitaQueries(IReceitaRepository receitaRepository)
        {
            _receitaRepository = receitaRepository;
        }

        public async Task<ReceitaDto?> BuscarReceitaPorIdAsync(Guid idReceita)
        {
            var receita = await _receitaRepository.BuscarPorId(idReceita);

            if (receita is null) return null;

            return new ReceitaDto
            {
                Id = receita.Id,
                IdCategoria = receita.IdCategoria,
                IdTag = receita.IdTag,
                IdUsuario = receita.IdUsuario,
                Valor = receita.Valor,
                Descricao = receita.Descricao,
                Data = receita.Data,
                FormaRecebimento = (int)receita.FormaRecebimento,
            };
        }

        public async Task<IEnumerable<ReceitaDto>> BuscarTodasReceitasAsync()
        {
            var receitas = await _receitaRepository.BuscarTodos();

            if (!receitas.Any()) return Enumerable.Empty<ReceitaDto>();

            return receitas.Select(r => new ReceitaDto
            {
                Id = r.Id,
                IdCategoria = r.IdCategoria,
                IdTag = r.IdTag,
                IdUsuario = r.IdUsuario,
                Valor = r.Valor,
                Descricao = r.Descricao,
                Data = r.Data,
                FormaRecebimento = (int)r.FormaRecebimento,
            });
        }
    }
}
