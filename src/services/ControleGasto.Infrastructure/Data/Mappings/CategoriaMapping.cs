using ControleGasto.Domain.Entities.Categorias;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ControleGasto.Infrastructure.Data.Mappings
{
    public sealed class CategoriaMapping : IEntityTypeConfiguration<Categoria>
    {
        public void Configure(EntityTypeBuilder<Categoria> builder)
        {
            builder.HasKey(Categoria => Categoria.Id);

            builder.Property(Categoria => Categoria.Nome)
               .IsRequired()
               .HasMaxLength(500);

            builder.Property(Categoria => Categoria.Cor)
              .IsRequired()
              .HasMaxLength(20);

            builder.ToTable("categorias");
        }
    }
}