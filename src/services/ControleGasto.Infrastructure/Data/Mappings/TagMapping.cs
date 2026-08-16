using ControleGasto.Domain.Entities.Tags;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ControleGasto.Infrastructure.Data.Mappings
{
    public sealed class TagMapping : IEntityTypeConfiguration<Tag>
    {
        public void Configure(EntityTypeBuilder<Tag> builder)
        {
            builder.HasKey(tag => tag.Id);

            builder.Property(tag => tag.Nome)
               .IsRequired()
               .HasMaxLength(100);

            builder.ToTable("tags");
        }
    }
}
