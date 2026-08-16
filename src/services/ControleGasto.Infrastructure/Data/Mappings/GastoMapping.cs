using ControleGasto.Domain.Entities.Gastos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ControleGasto.Infrastructure.Data.Mappings
{
    public sealed class GastoMapping : IEntityTypeConfiguration<Gasto>
    {
        public void Configure(EntityTypeBuilder<Gasto> builder)
        {
            builder.HasKey(gasto => gasto.Id);

            builder.Property(gasto => gasto.Valor)
                .IsRequired()
                .HasPrecision(18, 2);

            builder.Property(gasto => gasto.Descricao)
               .IsRequired()
               .HasMaxLength(500);

            builder.Property(gasto => gasto.Data)
               .IsRequired()
               .HasColumnType("date");

            builder.Property(gasto => gasto.FormaPagamento)
               .IsRequired()
               .HasColumnType("int");

            builder.Property(gasto => gasto.IdUsuario);

            builder.ToTable("gastos");

            builder.HasOne(g => g.Tag) 
                .WithMany()            
                .HasForeignKey(g => g.IdTag) 
                .IsRequired();

            builder.HasOne(g => g.Categoria)
                .WithMany()
                .HasForeignKey(g => g.IdCategoria)
                .IsRequired();
        }
    }
}

