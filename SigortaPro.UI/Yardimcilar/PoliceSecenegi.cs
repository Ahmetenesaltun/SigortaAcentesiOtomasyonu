using SigortaPro.Business.Servisler;

namespace SigortaPro.UI.Yardimcilar;

/// <summary>
/// Poliçe açılır listelerinde (ödeme ve hasar ekranları) bir satır:
/// poliçe no, tür, müşteri adı ve prim birlikte görünür.
/// </summary>
public sealed record PoliceSecenegi(int Id, string PoliceNo, string Tur, string Musteri, decimal Prim)
{
    public static List<PoliceSecenegi> Listele(PoliceServisi policeServisi) =>
        policeServisi.Listele()
            .OrderBy(p => p.PoliceNo)
            .Select(p => new PoliceSecenegi(p.Id, p.PoliceNo, p.PoliceTuru, p.Musteri?.AdSoyad ?? "", p.Prim))
            .ToList();
}
