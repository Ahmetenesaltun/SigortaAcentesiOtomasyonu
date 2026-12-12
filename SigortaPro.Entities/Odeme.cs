namespace SigortaPro.Entities;

/// <summary>Bir poliçenin taksit ödemesi.</summary>
public class Odeme
{
    public int Id { get; set; }

    public int PoliceId { get; set; }
    public Police? Police { get; set; }

    public int TaksitNo { get; set; }
    public decimal Tutar { get; set; }
    public DateTime VadeTarihi { get; set; }
    public bool OdendiMi { get; set; }

    // Ödenmediyse boş (null) kalır.
    public DateTime? OdemeTarihi { get; set; }

    // Vadesi geçmiş ve ödenmemiş mi? (hesaplanan özellik)
    public bool GecikmisMi => !OdendiMi && VadeTarihi.Date < DateTime.Today;
}
