namespace SigortaPro.Entities;

/// <summary>Konut sigortası: metrekare, bina yaşı ve deprem bölgesine göre prim.</summary>
public class KonutPolicesi : Police
{
    public int Metrekare { get; set; }
    public int BinaYasi { get; set; }

    /// <summary>1 (en riskli) ile 5 (en az riskli) arası deprem bölgesi.</summary>
    public int DepremBolgesi { get; set; } = 1;

    public override string PoliceTuru => "Konut";

    public override decimal PrimHesapla()
    {
        // Temel prim: metrekare başına 25 TL
        decimal prim = Metrekare * 25m;

        if (BinaYasi > 20) prim *= 1.30m;
        else if (BinaYasi > 10) prim *= 1.15m;

        decimal depremCarpani = DepremBolgesi switch
        {
            1 => 1.50m,
            2 => 1.30m,
            3 => 1.15m,
            4 => 1.05m,
            _ => 1.00m
        };

        return prim * depremCarpani;
    }

    // Aradan bir yıl geçtiği için bina yaşı bir artar.
    protected override Police OzelAlanlariKopyala() =>
        new KonutPolicesi { Metrekare = Metrekare, BinaYasi = BinaYasi + 1, DepremBolgesi = DepremBolgesi };
}
