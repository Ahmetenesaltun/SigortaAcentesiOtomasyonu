using SigortaPro.DataAccess.Repositories;
using SigortaPro.Entities;
using SigortaPro.Entities.Enums;

namespace SigortaPro.Business.Servisler;

/// <summary>Grafiklerde bir dilim / bir çubuk: etiket ve değer.</summary>
public record GrafikDegeri(string Etiket, decimal Deger);

/// <summary>Gösterge panelinde listelenen taksit (gecikmiş ya da 30 gün içinde vadesi gelecek).</summary>
public record TaksitUyarisi(string PoliceNo, string Musteri, int TaksitNo, DateTime VadeTarihi, decimal Tutar, bool GecikmisMi);

/// <summary>Gösterge panelinin (dashboard) tüm verisi tek nesnede.</summary>
public record DashboardOzeti(
    int MusteriSayisi,
    int AktifPoliceSayisi,
    decimal AktifPrimToplami,
    decimal TahsilEdilen,
    int GecikenTaksitSayisi,
    decimal GecikenTutar,
    int AcikHasarSayisi,
    List<GrafikDegeri> TureGorePoliceSayisi,
    List<GrafikDegeri> TureGorePrim,
    List<TaksitUyarisi> TaksitUyarilari);

/// <summary>
/// Açılış ekranındaki özet bilgileri hesaplar. Kayıt eklemez/silmez; sadece okur.
/// Hesaplamalar LINQ ile yapılır (Count, Sum, GroupBy).
/// </summary>
public class OzetServisi
{
    private const int YaklasanGunSayisi = 30;

    private readonly IRepository<Musteri> _musteriRepo;
    private readonly IRepository<Police> _policeRepo;
    private readonly IRepository<Odeme> _odemeRepo;
    private readonly IRepository<HasarDosyasi> _hasarRepo;

    public OzetServisi(IRepository<Musteri> musteriRepo, IRepository<Police> policeRepo,
        IRepository<Odeme> odemeRepo, IRepository<HasarDosyasi> hasarRepo)
    {
        _musteriRepo = musteriRepo;
        _policeRepo = policeRepo;
        _odemeRepo = odemeRepo;
        _hasarRepo = hasarRepo;
    }

    public DashboardOzeti OzetGetir()
    {
        // Poliçeler müşterileriyle, taksitler poliçeleriyle birlikte yüklenir (SQL JOIN).
        List<Police> policeler = _policeRepo.IliskiliGetir(p => p.Musteri);
        List<Odeme> taksitler = _odemeRepo.IliskiliGetir(o => o.Police);
        List<Police> aktifler = policeler.Where(p => p.Durum == PoliceDurumu.Aktif).ToList();
        List<Odeme> gecikenler = taksitler.Where(t => t.GecikmisMi).ToList();

        // Çok biçimlilik: PoliceTuru her alt sınıfta override edildiği için türe göre gruplanabiliyor.
        List<GrafikDegeri> tureGoreSayi = aktifler
            .GroupBy(p => p.PoliceTuru)
            .Select(g => new GrafikDegeri(g.Key, g.Count()))
            .OrderBy(g => g.Etiket).ToList();

        List<GrafikDegeri> tureGorePrim = aktifler
            .GroupBy(p => p.PoliceTuru)
            .Select(g => new GrafikDegeri(g.Key, g.Sum(p => p.Prim)))
            .OrderBy(g => g.Etiket).ToList();

        DateTime sinir = DateTime.Today.AddDays(YaklasanGunSayisi);
        List<TaksitUyarisi> uyarilar = taksitler
            .Where(t => !t.OdendiMi && t.VadeTarihi.Date <= sinir)
            .OrderBy(t => t.VadeTarihi)
            .Select(t => new TaksitUyarisi(
                t.Police?.PoliceNo ?? "", t.Police?.Musteri?.AdSoyad ?? "",
                t.TaksitNo, t.VadeTarihi, t.Tutar, t.GecikmisMi))
            .ToList();

        return new DashboardOzeti(
            MusteriSayisi: _musteriRepo.TumunuGetir().Count,
            AktifPoliceSayisi: aktifler.Count,
            AktifPrimToplami: aktifler.Sum(p => p.Prim),
            TahsilEdilen: taksitler.Where(t => t.OdendiMi).Sum(t => t.Tutar),
            GecikenTaksitSayisi: gecikenler.Count,
            GecikenTutar: gecikenler.Sum(t => t.Tutar),
            AcikHasarSayisi: _hasarRepo.Bul(h => h.Durum == HasarDurumu.Acik || h.Durum == HasarDurumu.Inceleniyor).Count,
            TureGorePoliceSayisi: tureGoreSayi,
            TureGorePrim: tureGorePrim,
            TaksitUyarilari: uyarilar);
    }
}
