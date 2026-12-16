using SigortaPro.Business.Exceptions;
using SigortaPro.DataAccess.Repositories;
using SigortaPro.Entities;

namespace SigortaPro.Business.Servisler;

/// <summary>Taksit/ödeme işlemleri ve kuralları.</summary>
public class OdemeServisi : ServisTemeli<Odeme>
{
    private readonly IRepository<Police> _policeRepo;

    public OdemeServisi(IRepository<Odeme> repo, IRepository<Police> policeRepo, Oturum oturum) : base(repo, oturum)
    {
        _policeRepo = policeRepo;
    }

    protected override string KayitAdi => "Ödeme";

    public List<Odeme> PoliceninOdemeleri(int policeId) =>
        Repo.Bul(o => o.PoliceId == policeId).OrderBy(o => o.TaksitNo).ToList();

    /// <summary>Poliçe primini eşit taksitlere böler; ilk taksit başlangıç tarihinde, diğerleri aylık.</summary>
    public List<Odeme> TaksitPlaniOlustur(int policeId, int taksitSayisi)
    {
        if (taksitSayisi is < 1 or > 12)
            throw new DogrulamaException("Taksit sayısı 1 ile 12 arasında olmalı.");

        Police police = _policeRepo.IdIleGetir(policeId)
            ?? throw new KayitBulunamadiException("Poliçe", policeId);

        if (Repo.Bul(o => o.PoliceId == policeId).Count > 0)
            throw new IsKuraliException($"{police.PoliceNo} numaralı poliçenin taksit planı zaten var.");

        decimal taksitTutari = Math.Round(police.Prim / taksitSayisi, 2);
        var taksitler = new List<Odeme>();

        for (int i = 1; i <= taksitSayisi; i++)
        {
            // Kuruş farkı son taksite eklenir, toplam primle birebir tutar.
            decimal tutar = i < taksitSayisi
                ? taksitTutari
                : police.Prim - taksitTutari * (taksitSayisi - 1);

            var odeme = new Odeme
            {
                PoliceId = policeId,
                TaksitNo = i,
                Tutar = tutar,
                VadeTarihi = police.BaslangicTarihi.AddMonths(i - 1)
            };
            Ekle(odeme);
            taksitler.Add(odeme);
        }
        return taksitler;
    }

    /// <summary>Taksiti ödendi olarak işaretler.</summary>
    public void OdemeYap(int odemeId)
    {
        Odeme odeme = Getir(odemeId);
        if (odeme.OdendiMi)
            throw new IsKuraliException($"{odeme.TaksitNo}. taksit zaten {odeme.OdemeTarihi:dd.MM.yyyy} tarihinde ödenmiş.");

        odeme.OdendiMi = true;
        odeme.OdemeTarihi = DateTime.Now;
        Guncelle(odeme);
    }

    protected override void Dogrula(Odeme odeme, List<string> hatalar)
    {
        if (_policeRepo.IdIleGetir(odeme.PoliceId) is null)
            hatalar.Add("Ödeme için poliçe seçilmeli.");
        if (odeme.TaksitNo < 1) hatalar.Add("Taksit numarası 1 veya daha büyük olmalı.");
        if (odeme.Tutar <= 0) hatalar.Add("Tutar sıfırdan büyük olmalı.");
        if (odeme.OdendiMi && odeme.OdemeTarihi is null)
            hatalar.Add("Ödenmiş taksitin ödeme tarihi girilmeli.");
    }

    protected override void SilmeKontrolu(Odeme odeme)
    {
        if (odeme.OdendiMi)
            throw new IsKuraliException("Ödenmiş bir taksit silinemez.");
    }
}
