using Liora.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Liora.Infrastructure.Configurations
{
    public class RefundConfiguration
        : IEntityTypeConfiguration<Refund>
    {
        public void Configure(EntityTypeBuilder<Refund> builder)
        {
            builder.ToTable("Refunds");

            builder.HasKey(r => r.Id);

            // One Payment can have one full Refund in this implementation
            builder.HasOne(r => r.Payment)
                .WithOne(p => p.Refund)
                .HasForeignKey<Refund>(r => r.PaymentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(r => r.Amount)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(r => r.Status)
                .IsRequired();

            builder.Property(r => r.RazorpayRefundId)
                .HasMaxLength(100);

            builder.Property(r => r.IdempotencyKey)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(r => r.Reason)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(r => r.CreatedAt)
                .IsRequired();

            // One refund record per payment
            builder.HasIndex(r => r.PaymentId)
                .IsUnique();

            // Prevent duplicate idempotency keys
            builder.HasIndex(r => r.IdempotencyKey)
                .IsUnique();

            // Razorpay refund ID must be unique when present
            builder.HasIndex(r => r.RazorpayRefundId)
                .IsUnique()
                .HasFilter("[RazorpayRefundId] IS NOT NULL");
        }
    }
}