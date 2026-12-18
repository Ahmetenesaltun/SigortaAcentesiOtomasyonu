using SigortaPro.DataAccess.Repositories;
using SigortaPro.Entities;
using SigortaPro.Entities.Enums;

namespace SigortaPro.Business.Servisler;

/// <summary>Hasar dosyası işlemleri ve kuralları.</summary>
public class HasarServisi : ServisTemeli<HasarDosyasi>
{
    private readonly IRepository<Police> _policeRepo;

    public HasarServisi(IRepository<HasarDosyasi> repo, IRepository<Police> policeRepo, Oturum oturum) : base(repo, oturum)
    {
        _policeRepo = policeRepo;
    }

    protected override string KayitAdi => "Hasar dosyası";

    /// <summary>Hasar dosyalarını poliçesi ve poliçenin müşterisiyle birlikte getirir.</summary>
    public override List<HasarDosyasi> Listele() => Repo.IliskiliGetir(h => h.Police!.Musteri);

    public List<HasarDosyasi> PoliceninHasarlari(int policeId) => Repo.Bul(h => h.PoliceId == policeId);

    protected override void Dogrula(HasarDosyasi hasar, List<string> hatalar)
    {
        if (string.IsNullOrWhiteSpace(hasar.Aciklama) || hasar.Aciklama.Trim().Length < 20)
            hatalar.Add("Hasar açıklaması en az 20 karakter olmalı (yapay zeka analizi için ayrıntı gerekli).");
        else if (hasar.Aciklama.Length > 2000)
            hatalar.Add("Hasar açıklaması en fazla 2000 karakter olabilir.");

        if (hasar.TahminiTutar <= 0) hatalar.Add("Tahmini tutar sıfırdan büyük olmalı.");
        if (hasar.Tarih.Date > DateTime.Today) hatalar.Add("Hasar tarihi ileri bir tarih olamaz.");

        Police? police = _policeRepo.IdIleGetir(hasar.PoliceId);
        if (police is null)
        {
            hatalar.Add("Hasar dosyası için poliçe seçilmeli.");
        }
        else if (hasar.Id == 0) // Sadece yeni dosya açılırken
        {
            if (police.Durum != PoliceDurumu.Aktif)
                hatalar.Add("Aktif olmayan poliçeye hasar dosyası açılamaz.");
            if (hasar.Tarih.Date < police.BaslangicTarihi.Date || hasar.Tarih.Date > police.BitisTarihi.Date)
                hatalar.Add("Hasar tarihi poliçenin geçerlilik süresi içinde olmalı.");
        }
    }
}
