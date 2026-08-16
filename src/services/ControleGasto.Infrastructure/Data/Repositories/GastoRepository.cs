using ControleGasto.Domain.Entities.Gastos;
using ControleGasto.Infrastructure.Data.Context;
using Core.Data;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace ControleGasto.Infrastructure.Data.Repositories
{
    public sealed class GastoRepository : IGastoRepository
    {
        private readonly DataContext _context;

        public GastoRepository(DataContext context)
        {
            _context = context;
        }

        public IUnitOfWork UnitOfWork => _context;

        public DbConnection GetConnection() => _context.Database.GetDbConnection();

        public void Adicionar(Gasto gasto)
        {
            _context.Gastos.Add(gasto);
        }

        public void Atualizar(Gasto gasto)
        {
            _context.Gastos.Update(gasto);
        }

        public async Task<Gasto?> BuscarPorId(Guid id)
        {
            return await _context.Gastos
                .Include(c => c.Categoria)
                .Include(t => t.Tag)
                .AsNoTracking()
                .FirstOrDefaultAsync(g => g.Id == id);
        }

        public async Task<IEnumerable<Gasto>> BuscarTodos()
        {
            return await _context.Gastos
                .Include(c => c.Categoria)
                .Include(t => t.Tag)
                .AsNoTracking()
                .ToListAsync();
        }

        public void Deletear(Gasto gasto)
        {
            _context.Gastos.Remove(gasto);
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}
