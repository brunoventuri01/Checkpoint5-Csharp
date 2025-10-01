using ImoveisApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ImoveisApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Imovel> Imoveis => Set<Imovel>();
    public DbSet<Lead> Leads => Set<Lead>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Imovel>()
            .HasMany(i => i.Leads)
            .WithOne(l => l.Imovel!)
            .HasForeignKey(l => l.ImovelId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Imovel>()
            .Property(p => p.Preco)
            .HasColumnType("decimal(18,2)");
    }
}