namespace SigortaPro.Entities;

/// <summary>Sağlık sigortası: sigortalının yaşına ve kronik hastalığına göre prim.</summary>
public class SaglikPolicesi : Police
{
    public int SigortaliYasi { get; set; }
    public bool KronikHastalikVarMi { get; set; }

    public override string PoliceTuru => "Sağlık";

    public override decimal PrimHesapla()
    {
        decimal prim = 5000m;

        if (SigortaliYasi < 18) prim *= 0.80m;
        else if (SigortaliYasi >= 60) prim *= 2.20m;
        else if (SigortaliYasi >= 40) prim *= 1.50m;

        if (KronikHastalikVarMi) prim *= 1.40m;

        return prim;
    }

    // Aradan bir yıl geçtiği için sigortalının yaşı bir artar.
    protected override Police OzelAlanlariKopyala() =>
        new SaglikPolicesi { SigortaliYasi = SigortaliYasi + 1, KronikHastalikVarMi = KronikHastalikVarMi };
}
