using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace SigortaPro.DataAccess;

/// <summary>
/// "dotnet ef" komutları (migration) çalışırken DbContext'i oluşturur
/// ve uygulama da bağlantı dizesini buradan alır.
/// Bağlantı dizesi repoya girmeyen appsettings.json dosyasından okunur.
/// </summary>
public class SigortaDbContextFactory : IDesignTimeDbContextFactory<SigortaDbContext>
{
    public SigortaDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<SigortaDbContext>()
            .UseSqlServer(BaglantiDizesiniOku())
            .Options;

        return new SigortaDbContext(options);
    }

    private static string BaglantiDizesiniOku()
    {
        // Önce programın çalıştığı klasöre, sonra UI projesinin klasörüne bakılır.
        string[] adayKlasorler =
        {
            AppContext.BaseDirectory,
            Directory.GetCurrentDirectory(),
            Path.Combine(Directory.GetCurrentDirectory(), "..", "SigortaPro.UI")
        };

        string? klasor = adayKlasorler.FirstOrDefault(k => File.Exists(Path.Combine(k, "appsettings.json")))
            ?? throw new FileNotFoundException(
                "appsettings.json bulunamadı. appsettings.example.json dosyasını kopyalayıp adını appsettings.json yapın.");

        IConfiguration ayarlar = new ConfigurationBuilder()
            .SetBasePath(klasor)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        return ayarlar.GetConnectionString("SigortaDb")
            ?? throw new InvalidOperationException("appsettings.json içinde 'SigortaDb' bağlantı dizesi yok.");
    }
}
