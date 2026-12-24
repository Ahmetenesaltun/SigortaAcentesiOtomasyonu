using SigortaPro.Entities.Enums;

namespace SigortaPro.Entities;

/// <summary>
/// Tüm poliçe türlerinin soyut temel sınıfı.
/// Her alt sınıf PrimHesapla() metodunu kendi kurallarıyla override eder (çok biçimlilik).
/// </summary>
public abstract class Police : IPrimHesaplanabilir
{
    public int Id { get; set; }
    public string PoliceNo { get; set; } = string.Empty;

    public int MusteriId { get; set; }
    public Musteri? Musteri { get; set; }

    public DateTime BaslangicTarihi { get; set; } = DateTime.Today;
    public DateTime BitisTarihi { get; set; } = DateTime.Today.AddYears(1);

    // Kapsülleme: Prim dışarıdan elle atanamaz, sadece PrimiGuncelle() ile hesaplanır.
    public decimal Prim { get; private set; }

    public PoliceDurumu Durum { get; set; } = PoliceDurumu.Aktif;

    /// <summary>Bu poliçe bir yenileme ise yenilenen (önceki) poliçenin Id'si, değilse boş.</summary>
    public int? OncekiPoliceId { get; set; }

    public List<Odeme> Odemeler { get; set; } = new();
    public List<HasarDosyasi> HasarDosyalari { get; set; } = new();

    // Ekranlarda gösterilecek poliçe türü adı (her alt sınıf kendi adını verir).
    public abstract string PoliceTuru { get; }

    // Soyut metot: gövdesi yok, alt sınıflar zorunlu olarak yazar.
    public abstract decimal PrimHesapla();

    /// <summary>Alt sınıfın PrimHesapla() sonucunu Prim alanına yazar.</summary>
    public void PrimiGuncelle()
    {
        Prim = Math.Round(PrimHesapla(), 2);
    }

    /// <summary>
    /// Yenileme için bir yıllık yeni poliçe hazırlar. Ortak alanlar burada, türe özel alanlar
    /// alt sınıfın OzelAlanlariKopyala() metodunda doldurulur (çok biçimlilik).
    /// </summary>
    public Police YenilemeOlustur(DateTime baslangic)
    {
        Police yeni = OzelAlanlariKopyala();
        yeni.MusteriId = MusteriId;
        yeni.OncekiPoliceId = Id;
        yeni.BaslangicTarihi = baslangic;
        yeni.BitisTarihi = baslangic.AddYears(1);
        return yeni;
    }

    /// <summary>Kendi türünden yeni bir nesne oluşturup türe özel alanları aktarır.</summary>
    protected abstract Police OzelAlanlariKopyala();
}
