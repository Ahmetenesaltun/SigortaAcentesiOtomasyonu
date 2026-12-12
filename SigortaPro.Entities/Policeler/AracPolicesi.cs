namespace SigortaPro.Entities;

/// <summary>
/// Kasko ve Trafik poliçelerinin ortak soyut sınıfı.
/// İkisi de bir araca bağlıdır ve hasarsızlık indirimi kullanır.
/// </summary>
public abstract class AracPolicesi : Police
{
    public int AracId { get; set; }
    public Arac? Arac { get; set; }

    /// <summary>0 (indirim yok) ile 5 arası hasarsızlık kademesi.</summary>
    public int HasarsizlikKademesi { get; set; }

    /// <summary>Her kademe %10 indirim, en fazla %50.</summary>
    protected decimal HasarsizlikCarpani()
    {
        int kademe = Math.Clamp(HasarsizlikKademesi, 0, 5);
        return 1m - kademe * 0.10m;
    }

    /// <summary>Prim hesabı için Arac bilgisinin yüklenmiş olması gerekir.</summary>
    protected Arac AraciGetir()
    {
        return Arac ?? throw new InvalidOperationException(
            "Prim hesaplamak için poliçeye ait araç bilgisi yüklenmemiş.");
    }
}
