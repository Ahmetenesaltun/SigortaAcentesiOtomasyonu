namespace SigortaPro.Entities;

/// <summary>Kasko: araç değeri ve yaşına göre prim, hasarsızlık indirimi uygulanır.</summary>
public class KaskoPolicesi : AracPolicesi
{
    public override string PoliceTuru => "Kasko";

    public override decimal PrimHesapla()
    {
        Arac arac = AraciGetir();

        // Temel prim: araç değerinin %2,5'i
        decimal prim = arac.Deger * 0.025m;

        // Eski araçlar daha riskli
        int aracYasi = DateTime.Today.Year - arac.Yil;
        if (aracYasi > 10) prim *= 1.30m;
        else if (aracYasi > 5) prim *= 1.15m;

        return prim * HasarsizlikCarpani();
    }

    protected override Police OzelAlanlariKopyala() =>
        new KaskoPolicesi { AracId = AracId, HasarsizlikKademesi = HasarsizlikKademesi };
}
