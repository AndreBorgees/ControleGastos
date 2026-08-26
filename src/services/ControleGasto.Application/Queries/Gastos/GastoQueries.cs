using ControleGasto.Application.DTOs;
using ControleGasto.Domain.Entities.Gastos;

namespace ControleGasto.Application.Queries.Gastos
{
    public sealed class GastoQueries : IGastoQueries
    {
        private readonly IGastoRepository _gastoRepository;

        public GastoQueries(IGastoRepository gastoRepository)
        {
            _gastoRepository = gastoRepository;
        }

        public async Task<GastoDto?> BuscarGastosPorIdAsync(Guid idGasto)
        {
            var gasto = await _gastoRepository.BuscarPorId(idGasto);

            if (gasto is null) return null;

            return new GastoDto
            {
                Id = gasto.Id,
                IdCategoria = gasto.IdCategoria,
                IdTag = gasto.IdTag,
                IdUsuario = gasto.IdUsuario,
                Valor = gasto.Valor,
                Descricao = gasto.Descricao,
                Data = gasto.Data,
                FormaPagamento = (int)gasto.FormaPagamento,
            };
        }

        public async Task<IEnumerable<GastoDto>> BuscarTodosGastosAsync()
        {
            var gasto = await _gastoRepository.BuscarTodos();

            if (gasto.Count() <= 0) return Enumerable.Empty<GastoDto>();

            return gasto.Select(g => new GastoDto
            {
                Id = g.Id,
                IdCategoria = g.IdCategoria,
                IdTag = g.IdTag,
                IdUsuario = g.IdUsuario,
                Valor = g.Valor,
                Descricao = g.Descricao,
                Data = g.Data,
                FormaPagamento = (int)g.FormaPagamento,
            });
        }
    }
}
