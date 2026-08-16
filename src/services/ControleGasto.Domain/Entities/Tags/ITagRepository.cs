using Core.Data;
using System.Data.Common;

namespace ControleGasto.Domain.Entities.Tags
{
    public interface ITagRepository : IRepository<Tag>
    {
        Task<Tag?> BuscarPorId(Guid id);
        Task<IEnumerable<Tag>> BuscarTodos();
        void Adicionar(Tag tag);
        void Atualizar(Tag tag);
        void Deletear(Tag gasto);
        DbConnection GetConnection();
    }
}
