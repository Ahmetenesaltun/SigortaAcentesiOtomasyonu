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

    private static string BaglantiDizesiniOku() =>
        Ayarlar.Oku().GetConnectionString("SigortaDb")
            ?? throw new InvalidOperationException("appsettings.json içinde 'SigortaDb' bağlantı dizesi yok.");
}
