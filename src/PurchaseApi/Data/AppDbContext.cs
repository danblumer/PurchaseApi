using Microsoft.EntityFrameworkCore;
using PurchaseApi.Models;

namespace PurchaseApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Purchase> Purchases { get; set; } = null!;
    public DbSet<ExchangeRate> ExchangeRates { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Purchase>(b =>
        {
            b.HasKey(p => p.Id);
            b.Property(p => p.Description).HasMaxLength(50).IsRequired();
            b.Property(p => p.AmountUsd).HasPrecision(12,2);
        });

        modelBuilder.Entity<ExchangeRate>(b =>
        {
            b.HasKey(e => e.Id);
            b.Property(e => e.Currency).HasMaxLength(3).IsRequired();
            b.Property(e => e.Rate).HasPrecision(18,8);
            b.HasIndex(e => new { e.Currency, e.RateDate });
        });
    }
}
