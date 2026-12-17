using SigortaPro.Business.Exceptions;
using SigortaPro.Business.Yardimcilar;
using SigortaPro.DataAccess.Repositories;
using SigortaPro.Entities;

namespace SigortaPro.Business.Servisler;

/// <summary>Araç işlemleri ve kuralları.</summary>
public class AracServisi : ServisTemeli<Arac>
{
    private readonly IRepository<Musteri> _musteriRepo;
    private readonly IRepository<AracPolicesi> _aracPolicesiRepo;

    public AracServisi(IRepository<Arac> repo, IRepository<Musteri> musteriRepo,
                       IRepository<AracPolicesi> aracPolicesiRepo, Oturum oturum) : base(repo, oturum)
    {
        _musteriRepo = musteriRepo;
        _aracPolicesiRepo = aracPolicesiRepo;
    }

    protected override string KayitAdi => "Araç";

    /// <summary>Araçları sahibi olan müşteriyle birlikte getirir (listede müşteri adı görünsün).</summary>
    public override List<Arac> Listele() => Repo.IliskiliGetir(a => a.Musteri);

    public List<Arac> MusterininAraclari(int musteriId) => Repo.Bul(a => a.MusteriId == musteriId);

    protected override void Dogrula(Arac arac, List<string> hatalar)
    {
        arac.Plaka = Kontrol.PlakaDuzenle(arac.Plaka); // "34 abc 123" -> "34ABC123"

        if (!Kontrol.PlakaGecerliMi(arac.Plaka))
            hatalar.Add("Plaka geçersiz (örnek: 34ABC123).");
        else if (Repo.Bul(a => a.Plaka == arac.Plaka && a.Id != arac.Id).Count > 0)
            hatalar.Add("Bu plaka ile kayıtlı başka bir araç var.");

        if (string.IsNullOrWhiteSpace(arac.Marka)) hatalar.Add("Marka boş bırakılamaz.");
        if (string.IsNullOrWhiteSpace(arac.Model)) hatalar.Add("Model boş bırakılamaz.");

        int buYil = DateTime.Today.Year;
        if (arac.Yil < 1950 || arac.Yil > buYil + 1)
            hatalar.Add($"Model yılı 1950 ile {buYil + 1} arasında olmalı.");

        if (arac.Deger <= 0) hatalar.Add("Araç değeri sıfırdan büyük olmalı.");

        if (_musteriRepo.IdIleGetir(arac.MusteriId) is null)
            hatalar.Add("Aracın sahibi olan müşteri seçilmeli.");
    }

    protected override void SilmeKontrolu(Arac arac)
    {
        if (_aracPolicesiRepo.Bul(p => p.AracId == arac.Id).Count > 0)
            throw new IsKuraliException($"{arac.Plaka} plakalı araca bağlı poliçe var, araç silinemez.");
    }
}
