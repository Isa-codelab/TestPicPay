using System;
using Microsoft.EntityFrameworkCore;
using TestPicPay.Models;

namespace TestPicPay.Data
{
    public class AppDbContext  : DbContext
    {
        public AppDbContext( DbContextOptions<AppDbContext> options) : base(options){}

        public DbSet<User> User => Set<User>();
        public DbSet<Transaction> Transaction => Set<Transaction>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Document)
                .IsUnique();
            
            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Payer)
                .WithMany()
                .HasForeignKey(t => t.PayerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Payee)
                .WithMany()
                .HasForeignKey(t => t.PayeeId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}