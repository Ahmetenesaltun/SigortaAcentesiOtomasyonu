namespace SigortaPro.Entities;

/// <summary>
/// Müşteri ve Personel'in ortak özelliklerini tutan soyut (abstract) temel sınıf.
/// Doğrudan "new Kisi()" yapılamaz; sadece kalıtım için vardır.
/// </summary>
public abstract class Kisi
{
    private string _ad = string.Empty;
    private string _soyad = string.Empty;

    public int Id { get; set; }

    // Kapsülleme: değer atanırken baştaki/sondaki boşluklar temizlenir.
    public string Ad
    {
        get => _ad;
        set => _ad = value?.Trim() ?? string.Empty;
    }

    public string Soyad
    {
        get => _soyad;
        set => _soyad = value?.Trim() ?? string.Empty;
    }

    public string TcKimlikNo { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public string? Eposta { get; set; }

    // Sadece okunabilir, hesaplanan özellik (veritabanına yazılmaz).
    public string AdSoyad => $"{Ad} {Soyad}";

    public override string ToString() => AdSoyad;
}
