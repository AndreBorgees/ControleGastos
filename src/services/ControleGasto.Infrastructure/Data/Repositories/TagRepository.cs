using ControleGasto.Domain.Entities.Tags;
using ControleGasto.Infrastructure.Data.Context;
using Core.Data;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace ControleGasto.Infrastructure.Data.Repositories
{
    public sealed class TagRepository : ITagRepository
    {
        private readonly DataContext _context;

        public TagRepository(DataContext context)
        {
            _context = context;
        }

        public IUnitOfWork UnitOfWork => _context;

        public DbConnection GetConnection() => _context.Database.GetDbConnection();

        public void Adicionar(Tag tag)
        {
            _context.Tags.Add(tag);
        }

        public void Atualizar(Tag tag)
        {
            _context.Tags.Update(tag);
        }

        public async Task<Tag?> BuscarPorId(Guid id)
        {
            return await _context.Tags
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<IEnumerable<Tag>> BuscarTodos()
        {
            return await _context.Tags
                .AsNoTracking()
                .ToListAsync();
        }

        public void Deletear(Tag tag)
        {
            _context.Tags.Remove(tag);
        }

        public void Dispose()
        {
            _context?.Dispose();
        }   
    }
}
