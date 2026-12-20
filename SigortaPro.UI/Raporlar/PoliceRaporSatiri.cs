namespace SigortaPro.UI.Raporlar;

/// <summary>Poliçe raporundaki bir satır. Rapor sadece bu basit nesneleri bilir, veritabanını bilmez.</summary>
public sealed record PoliceRaporSatiri(
    string PoliceNo, string Tur, string Musteri, string Detay,
    DateTime BaslangicTarihi, DateTime BitisTarihi, string Durum, decimal Prim);
