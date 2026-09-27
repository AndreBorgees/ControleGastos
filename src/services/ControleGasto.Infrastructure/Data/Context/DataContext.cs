using ControleGasto.Domain.Entities.Categorias;
using ControleGasto.Domain.Entities.Gastos;
using ControleGasto.Domain.Entities.Receitas;
using ControleGasto.Domain.Entities.Tags;
using Core.Data;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;

namespace ControleGasto.Infrastructure.Data.Context
{
    public class DataContext(DbContextOptions<DataContext> options) : DbContext(options), IUnitOfWork
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Ignore<ValidationResult>();
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(DataContext).Assembly);
          
            base.OnModelCreating(modelBuilder);
        }
        
        public DbSet<Gasto> Gastos { get; set; }
        public DbSet<Receita> Receitas { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<Categoria> Categorias { get; set; }

        public async Task<bool> CommitAsync(CancellationToken cancellationToken = default)
        {
            return await base.SaveChangesAsync(cancellationToken) > 0;
        }
    }
}

