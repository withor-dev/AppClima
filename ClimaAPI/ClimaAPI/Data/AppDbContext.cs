using ClimaAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ClimaAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Clima> Climas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Clima>().HasIndex(w => new { w.Cidade, w.Data });
    }
}