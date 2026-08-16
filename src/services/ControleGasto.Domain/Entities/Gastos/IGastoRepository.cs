using Core.Data;
using System.Data.Common;

namespace ControleGasto.Domain.Entities.Gastos
{
    public interface IGastoRepository : IRepository<Gasto>
    {
        Task<Gasto?> BuscarPorId(Guid id);
        Task<IEnumerable<Gasto>> BuscarTodos();
        void Adicionar(Gasto gasto);
        void Atualizar(Gasto gasto);
        void Deletear(Gasto gasto);
        DbConnection GetConnection();
    }
}
