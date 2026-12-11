using Microsoft.EntityFrameworkCore;
using Liora.Domain.Entities;
using PaymentEntity = Liora.Domain.Entities.Payment;
using System;
using System.Collections.Generic;
using System.Text;

namespace Liora.Infrastructure.Data
{
    public class LioraDbContext : DbContext
    {
        public LioraDbContext(DbContextOptions<LioraDbContext> options) 
            : base(options) { }


        public DbSet<Product> Products { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<WishlistItem> WishlistItems { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<PaymentEntity> Payments { get; set; }
        public DbSet<Refund> Refunds { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(LioraDbContext).Assembly);
        }
      
    }
}
