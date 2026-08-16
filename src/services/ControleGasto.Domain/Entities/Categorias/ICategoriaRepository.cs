using Core.Data;
using System.Data.Common;

namespace ControleGasto.Domain.Entities.Categorias
{
    public interface ICategoriaRepository : IRepository<Categoria>
    {
        Task<Categoria?> BuscarPorId(Guid id);
        Task<IEnumerable<Categoria>> BuscarTodos();
        void Adicionar(Categoria categoria);
        void Atualizar(Categoria gasto);
        void Deletear(Categoria gasto);
        DbConnection GetConnection();
    }
}
