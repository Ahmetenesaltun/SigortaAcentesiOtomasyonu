using SigortaPro.Business.Exceptions;
using SigortaPro.DataAccess.Repositories;
using SigortaPro.Entities;
using SigortaPro.Entities.Enums;

namespace SigortaPro.Business.Servisler;

/// <summary>Müşteri işlemleri ve kuralları.</summary>
public class MusteriServisi : ServisTemeli<Musteri>
{
    private readonly IRepository<Police> _policeRepo;

    public MusteriServisi(IRepository<Musteri> repo, IRepository<Police> policeRepo, Oturum oturum) : base(repo, oturum)
    {
        _policeRepo = policeRepo;
    }

    protected override string KayitAdi => "Müşteri";

    protected override void Dogrula(Musteri musteri, List<string> hatalar)
    {
        KisiKurallari.Dogrula(musteri, hatalar);

        if (musteri.Adres?.Length > 250)
            hatalar.Add("Adres en fazla 250 karakter olabilir.");

        // Aynı TC ile başka bir müşteri var mı? (kendisi hariç)
        if (Repo.Bul(m => m.TcKimlikNo == musteri.TcKimlikNo && m.Id != musteri.Id).Count > 0)
            hatalar.Add("Bu TC Kimlik No ile kayıtlı başka bir müşteri var.");
    }

    protected override void SilmeKontrolu(Musteri musteri)
    {
        bool aktifPoliceVar = _policeRepo
            .Bul(p => p.MusteriId == musteri.Id && p.Durum == PoliceDurumu.Aktif).Count > 0;

        if (aktifPoliceVar)
            throw new IsKuraliException(
                $"{musteri.AdSoyad} adlı müşterinin aktif poliçesi var. Önce poliçeleri iptal edin.");
    }
}
