using Microsoft.EntityFrameworkCore;
using SigortaPro.Business.YapayZeka;
using SigortaPro.DataAccess;
using SigortaPro.DataAccess.Repositories;
using SigortaPro.Entities;

namespace SigortaPro.Business.Servisler;

/// <summary>
/// Uygulama açılırken bir kez oluşturulur; veritabanı bağlantısını ve tüm servisleri hazırlar.
/// Bütün servisler AYNI DbContext'i paylaşır, böylece bir serviste yüklenen kayıt
/// diğer serviste de tanınır. UI katmanı sadece bu sınıfı bilir, DataAccess'e doğrudan dokunmaz.
/// </summary>
public sealed class ServisFabrikasi : IDisposable
{
    private readonly SigortaDbContext _context;

    /// <summary>Giriş yapan personel (tüm servisler aynı oturumu görür).</summary>
    public Oturum Oturum { get; } = new();

    public PersonelServisi Personel { get; }
    public MusteriServisi Musteri { get; }
    public AracServisi Arac { get; }
    public PoliceServisi Police { get; }
    public OdemeServisi Odeme { get; }
    public HasarServisi Hasar { get; }
    public OzetServisi Ozet { get; }

    public ServisFabrikasi()
    {
        // Bağlantı dizesi appsettings.json dosyasından okunur.
        _context = new SigortaDbContextFactory().CreateDbContext(Array.Empty<string>());

        var musteriRepo = new Repository<Musteri>(_context);
        var aracRepo = new Repository<Arac>(_context);
        var policeRepo = new Repository<Police>(_context);
        var odemeRepo = new Repository<Odeme>(_context);

        Personel = new PersonelServisi(new Repository<Personel>(_context), Oturum);
        Musteri = new MusteriServisi(musteriRepo, policeRepo, Oturum);
        Arac = new AracServisi(aracRepo, musteriRepo, new Repository<AracPolicesi>(_context), Oturum);
        Police = new PoliceServisi(policeRepo, musteriRepo, aracRepo, odemeRepo, Oturum);
        Odeme = new OdemeServisi(odemeRepo, policeRepo, Oturum);
        var hasarRepo = new Repository<HasarDosyasi>(_context);
        Hasar = new HasarServisi(hasarRepo, policeRepo, new YedekliYapayZekaServisi(new GeminiServisi(), new OllamaServisi()), Oturum);
        Ozet = new OzetServisi(musteriRepo, policeRepo, odemeRepo, hasarRepo);
    }

    /// <summary>
    /// Veritabanını kullanıma hazırlar. Veritabanı yoksa (ör. program yeni kurulduysa) tabloları ve
    /// demo verilerini migration'lardan oluşturur; varsa eksik migration'ları uygular, yoksa bir şey yapmaz.
    /// LocalDB bir süre kullanılmayınca kendini kapattığı ve açılması zaman alabildiği için 3 saniye arayla 5 kez denenir.
    /// </summary>
    public void VeritabaniniHazirla()
    {
        for (int deneme = 1; ; deneme++)
        {
            try
            {
                _context.Database.Migrate();
                return;
            }
            catch (Exception) when (deneme < 5)
            {
                Thread.Sleep(3000);
            }
        }
    }

    public void Dispose() => _context.Dispose();
}
