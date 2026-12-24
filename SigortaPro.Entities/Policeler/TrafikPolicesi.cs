using SigortaPro.Entities.Enums;

namespace SigortaPro.Entities;

/// <summary>Trafik sigortası: araç tipine göre sabit taban prim, hasarsızlık indirimi uygulanır.</summary>
public class TrafikPolicesi : AracPolicesi
{
    public override string PoliceTuru => "Trafik";

    public override decimal PrimHesapla()
    {
        Arac arac = AraciGetir();

        decimal tabanPrim = arac.AracTipi switch
        {
            AracTipi.Motosiklet => 1500m,
            AracTipi.Otomobil => 3000m,
            AracTipi.Kamyonet => 4500m,
            AracTipi.Kamyon => 7000m,
            AracTipi.Otobus => 8000m,
            _ => 3000m
        };

        return tabanPrim * HasarsizlikCarpani();
    }

    protected override Police OzelAlanlariKopyala() =>
        new TrafikPolicesi { AracId = AracId, HasarsizlikKademesi = HasarsizlikKademesi };
}
