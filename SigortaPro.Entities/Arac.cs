using SigortaPro.Entities.Enums;

namespace SigortaPro.Entities;

/// <summary>Müşteriye ait araç. Kasko ve Trafik poliçeleri araca bağlanır.</summary>
public class Arac
{
    public int Id { get; set; }
    public string Plaka { get; set; } = string.Empty;
    public string Marka { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Yil { get; set; }
    public AracTipi AracTipi { get; set; } = AracTipi.Otomobil;

    /// <summary>Aracın güncel piyasa değeri (TL).</summary>
    public decimal Deger { get; set; }

    public int MusteriId { get; set; }
    public Musteri? Musteri { get; set; }

    public override string ToString() => $"{Plaka} - {Marka} {Model}";
}
