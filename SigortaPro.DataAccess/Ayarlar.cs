using Microsoft.Extensions.Configuration;

namespace SigortaPro.DataAccess;

/// <summary>
/// appsettings.json dosyasını bulup okur. Bağlantı dizesi ve Gemini API anahtarı bu dosyada durur.
/// Dosya .gitignore'da olduğu için gizli bilgiler GitHub'a gitmez.
/// </summary>
public static class Ayarlar
{
    private static IConfiguration? _ayarlar;

    /// <summary>Ayarları ilk istendiğinde bir kez okur, sonra aynı nesneyi döndürür.</summary>
    public static IConfiguration Oku()
    {
        if (_ayarlar is not null) return _ayarlar;

        // Önce programın çalıştığı klasöre, sonra UI projesinin klasörüne bakılır.
        string[] adayKlasorler =
        {
            AppContext.BaseDirectory,
            Directory.GetCurrentDirectory(),
            Path.Combine(Directory.GetCurrentDirectory(), "..", "SigortaPro.UI")
        };

        string klasor = adayKlasorler.FirstOrDefault(k => File.Exists(Path.Combine(k, "appsettings.json")))
            ?? throw new FileNotFoundException(
                "appsettings.json bulunamadı. appsettings.example.json dosyasını kopyalayıp adını appsettings.json yapın.");

        _ayarlar = new ConfigurationBuilder()
            .SetBasePath(klasor)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        return _ayarlar;
    }
}
