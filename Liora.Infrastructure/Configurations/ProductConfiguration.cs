using Liora.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Liora.Infrastructure.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("Products");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(p => p.Category)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(p => p.Price)
                .HasPrecision(18, 2);

            builder.Property(p => p.OriginalPrice)
                .HasPrecision(18, 2);

            builder.Property(p => p.Rating)
                .HasPrecision(3, 2);

            builder.Property(p => p.Image)
                .HasMaxLength(500);

            builder.Property(p => p.Material)
                .HasMaxLength(100);

            builder.Property(p => p.Description)
                .HasMaxLength(1000);
        }
    }
}
