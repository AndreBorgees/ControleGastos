using ControleGasto.Domain.Entities.Receitas;
using ControleGasto.Infrastructure.Data.Context;
using Core.Data;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace ControleGasto.Infrastructure.Data.Repositories
{
    public sealed class ReceitaRepository : IReceitaRepository
    {
        private readonly DataContext _context;

        public ReceitaRepository(DataContext context)
        {
            _context = context;
        }

        public IUnitOfWork UnitOfWork => _context;

        public DbConnection GetConnection() => _context.Database.GetDbConnection();

        public void Adicionar(Receita receita)
        {
            _context.Receitas.Add(receita);
        }

        public void Atualizar(Receita receita)
        {
            _context.Receitas.Update(receita);
        }

        public async Task<Receita?> BuscarPorId(Guid id)
        {
            return await _context.Receitas
                .Include(c => c.Categoria)
                .Include(t => t.Tag)
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<IEnumerable<Receita>> BuscarTodos()
        {
            return await _context.Receitas
                .Include(c => c.Categoria)
                .Include(t => t.Tag)
                .AsNoTracking()
                .ToListAsync();
        }

        public void Deletear(Receita receita)
        {
            _context.Receitas.Remove(receita);
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}
