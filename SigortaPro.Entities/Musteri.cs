namespace SigortaPro.Entities;

/// <summary>Acentenin müşterisi. Kisi sınıfından kalıtım alır.</summary>
public class Musteri : Kisi
{
    public string? Adres { get; set; }
    public DateTime KayitTarihi { get; set; } = DateTime.Now;

    // Bire-çok ilişkiler: bir müşterinin birden fazla aracı ve poliçesi olabilir.
    public List<Arac> Araclar { get; set; } = new();
    public List<Police> Policeler { get; set; } = new();
}
