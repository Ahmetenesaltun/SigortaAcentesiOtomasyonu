using Microsoft.EntityFrameworkCore;
using SigortaPro.Entities;

namespace SigortaPro.DataAccess;

/// <summary>
/// Veritabanı ile uygulama arasındaki köprü. Her DbSet bir tabloyu temsil eder.
/// </summary>
public class SigortaDbContext : DbContext
{
    public SigortaDbContext(DbContextOptions<SigortaDbContext> options) : base(options)
    {
    }

    public DbSet<Musteri> Musteriler => Set<Musteri>();
    public DbSet<Personel> Personeller => Set<Personel>();
    public DbSet<Arac> Araclar => Set<Arac>();
    public DbSet<Police> Policeler => Set<Police>();
    public DbSet<Odeme> Odemeler => Set<Odeme>();
    public DbSet<HasarDosyasi> HasarDosyalari => Set<HasarDosyasi>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Tüm para alanları veritabanında decimal(18,2) olarak saklanır.
        configurationBuilder.Properties<decimal>().HavePrecision(18, 2);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configurations klasöründeki tüm IEntityTypeConfiguration sınıflarını uygular.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SigortaDbContext).Assembly);

        // Başlangıç (örnek) verileri
        SeedData.Ekle(modelBuilder);
    }
}
