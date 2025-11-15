using BookStoreWebApi.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace BookStoreWebApi.DataBase
{
    public class AppDbContext:IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> op) : base(op)
        {

        }
        public DbSet<Book> Books { get; set; }
        public DbSet<Writer> Writers { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<Order> Orders { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<Writer>(e =>
            {
                e.ToTable("Writers");
                e.HasKey(w => w.WriterId);
                e.Property(w => w.WriterId).ValueGeneratedOnAdd();
                e.HasIndex(w => w.UserId).IsUnique();

                e.HasOne(w => w.User).WithOne(u => u.Writer)
                .HasForeignKey<Writer>(w => w.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            }
            );
            builder.Entity<Book>(e =>
            {
                e.ToTable("Books");
                e.HasKey(b => b.BookId);
                e.Property(b => b.BookId).ValueGeneratedOnAdd();
                e.Property(b => b.Price).HasColumnType("DECIMAL(10,2)");

                e.HasOne(b => b.Writer).WithMany(w => w.Books).HasForeignKey(b => b.WriterId)
                .OnDelete(DeleteBehavior.Cascade);

            });
            builder.Entity<Payment>(e => e.ToTable("Payments"));
            builder.Entity<Cart>(e => e.ToTable("Carts"));
            builder.Entity<CartItem>(e => e.ToTable("CartItems"));
            builder.Entity<Order>(e => e.ToTable("Orders"));
            builder.Entity<OrderItem>(e => e.ToTable("OrderItems"));

            builder.Entity<CartItem>()
            .HasOne(ci => ci.Cart)
            .WithMany(c => c.Items)
            .HasForeignKey(ci => ci.CartId)
            .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
