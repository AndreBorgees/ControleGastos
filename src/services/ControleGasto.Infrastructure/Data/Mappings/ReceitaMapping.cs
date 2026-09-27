using ControleGasto.Domain.Entities.Receitas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ControleGasto.Infrastructure.Data.Mappings
{
    public sealed class ReceitaMapping : IEntityTypeConfiguration<Receita>
    {
        public void Configure(EntityTypeBuilder<Receita> builder)
        {
            builder.HasKey(receita => receita.Id);

            builder.Property(receita => receita.Valor)
                .IsRequired()
                .HasPrecision(18, 2);

            builder.Property(receita => receita.Descricao)
               .IsRequired()
               .HasMaxLength(500);

            builder.Property(receita => receita.Data)
               .IsRequired()
               .HasColumnType("date");

            builder.Property(receita => receita.FormaRecebimento)
               .IsRequired()
               .HasColumnType("int");

            builder.Property(receita => receita.IdUsuario);

            builder.ToTable("receitas");

            builder.HasOne(r => r.Tag)
                .WithMany()
                .HasForeignKey(r => r.IdTag)
                .IsRequired();

            builder.HasOne(r => r.Categoria)
                .WithMany()
                .HasForeignKey(r => r.IdCategoria)
                .IsRequired();
        }
    }
}
