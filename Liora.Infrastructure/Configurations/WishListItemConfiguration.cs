using Liora.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata;
using System;
using System.Collections.Generic;
using System.Text;

namespace Liora.Infrastructure.Configurations
{
    public class WishListItemConfiguration : IEntityTypeConfiguration<WishlistItem>
    {
        public void Configure(EntityTypeBuilder<WishlistItem> builder)
        {
            builder.ToTable("WishlistItems");

            // Primary Key
            builder.HasKey(w => w.Id);

            // User Relationship
            builder.HasOne(w => w.User)
                .WithMany()
                .HasForeignKey(w => w.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Product Relationship
            builder.HasOne(w => w.Product)
                .WithMany()
                .HasForeignKey(w => w.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            // Prevent duplicate products in the same user's wishlist
            builder.HasIndex(w => new { w.UserId, w.ProductId })
                .IsUnique();

            // CreatedAt configuration
            builder.Property(w => w.CreatedAt)
                .IsRequired();
        }
    }
}
