using SigortaPro.Entities.Enums;

namespace SigortaPro.Entities;

/// <summary>Bir poliçeye açılan hasar kaydı. Yapay zeka özeti ve risk seviyesi burada tutulur.</summary>
public class HasarDosyasi
{
    public int Id { get; set; }

    public int PoliceId { get; set; }
    public Police? Police { get; set; }

    public DateTime Tarih { get; set; } = DateTime.Today;
    public string Aciklama { get; set; } = string.Empty;
    public decimal TahminiTutar { get; set; }
    public HasarDurumu Durum { get; set; } = HasarDurumu.Acik;

    // Yapay zeka analizi yapılana kadar boş (null) kalır.
    public string? YapayZekaOzeti { get; set; }
    public RiskSeviyesi? RiskSeviyesi { get; set; }
}
