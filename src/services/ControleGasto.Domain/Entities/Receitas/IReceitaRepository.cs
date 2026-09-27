using Core.Data;
using System.Data.Common;

namespace ControleGasto.Domain.Entities.Receitas
{
    public interface IReceitaRepository : IRepository<Receita>
    {
        Task<Receita?> BuscarPorId(Guid id);
        Task<IEnumerable<Receita>> BuscarTodos();
        void Adicionar(Receita receita);
        void Atualizar(Receita receita);
        void Deletear(Receita receita);
        DbConnection GetConnection();
    }
}
