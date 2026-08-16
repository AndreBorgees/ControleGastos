using ControleGasto.Domain.Entities.Categorias;
using ControleGasto.Infrastructure.Data.Context;
using Core.Data;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace ControleGasto.Infrastructure.Data.Repositories
{
    public sealed class CategoriaRepository : ICategoriaRepository
    {
        private readonly DataContext _context;

        public CategoriaRepository(DataContext context)
        {
            _context = context;
        }

        public IUnitOfWork UnitOfWork => _context;

        public DbConnection GetConnection() => _context.Database.GetDbConnection();

        public void Adicionar(Categoria categoria)
        {
            _context.Categorias.Add(categoria);
        }

        public void Atualizar(Categoria categoria)
        {
            _context.Categorias.Update(categoria);
        }

        public async Task<Categoria?> BuscarPorId(Guid id)
        {
            return await _context.Categorias
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<Categoria>> BuscarTodos()
        {
            return await _context.Categorias
                .AsNoTracking()
                .ToListAsync();
        }

        public void Deletear(Categoria categoria)
        {
            _context.Categorias.Remove(categoria);
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}
