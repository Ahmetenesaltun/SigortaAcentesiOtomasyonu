using SigortaPro.Business.Exceptions;
using SigortaPro.DataAccess.Repositories;
using SigortaPro.Entities;
using SigortaPro.Entities.Enums;

namespace SigortaPro.Business.Servisler;

/// <summary>
/// Poliçe işlemleri. Prim, poliçenin kendi PrimHesapla() metoduyla hesaplanır:
/// hangi alt sınıf (Kasko, Trafik, Konut, Sağlık) gelirse onun formülü çalışır (çok biçimlilik).
/// </summary>
public class PoliceServisi : ServisTemeli<Police>
{
    private readonly IRepository<Musteri> _musteriRepo;
    private readonly IRepository<Arac> _aracRepo;
    private readonly IRepository<Odeme> _odemeRepo;

    public PoliceServisi(IRepository<Police> repo, IRepository<Musteri> musteriRepo,
                         IRepository<Arac> aracRepo, IRepository<Odeme> odemeRepo, Oturum oturum) : base(repo, oturum)
    {
        _musteriRepo = musteriRepo;
        _aracRepo = aracRepo;
        _odemeRepo = odemeRepo;
    }

    protected override string KayitAdi => "Poliçe";

    /// <summary>
    /// Poliçeleri müşterisiyle, Kasko/Trafik ise aracıyla birlikte getirir.
    /// "(AracPolicesi)p" dönüşümü: araç bilgisi sadece araç poliçelerinde var.
    /// </summary>
    public override List<Police> Listele() =>
        Repo.IliskiliGetir(p => p.Musteri, p => ((AracPolicesi)p).Arac);

    public List<Police> MusterininPoliceleri(int musteriId) => Repo.Bul(p => p.MusteriId == musteriId);

    /// <summary>Kaydetmeden primi hesaplar (ekranda önizleme için).</summary>
    public decimal PrimHesapla(Police police)
    {
        DogrulaVeFirlat(police);
        AraciYukle(police);
        return Math.Round(police.PrimHesapla(), 2);
    }

    public override void Ekle(Police police)
    {
        if (string.IsNullOrWhiteSpace(police.PoliceNo))
            police.PoliceNo = PoliceNoUret(police);

        DogrulaVeFirlat(police);
        AraciYukle(police);
        police.PrimiGuncelle();      // Prim otomatik hesaplanır
        Calistir(() => Repo.Ekle(police));
    }

    public override void Guncelle(Police police)
    {
        DogrulaVeFirlat(police);
        AraciYukle(police);

        // İptal edilen veya süresi dolan poliçenin primi artık değişmez.
        if (police.Durum == PoliceDurumu.Aktif)
        {
            decimal eskiPrim = police.Prim;
            police.PrimiGuncelle();      // Bilgiler değiştiyse prim yeniden hesaplanır
            if (police.Prim != eskiPrim)
                TaksitleriUyarla(police);
        }
        Calistir(() => Repo.Guncelle(police));
    }

    /// <summary>
    /// Prim değişince taksit toplamı da yeni primle aynı kalsın diye kalan tutarı
    /// ödenmemiş taksitlere eşit böler. Ödenmiş taksitlere dokunulmaz.
    /// </summary>
    private void TaksitleriUyarla(Police police)
    {
        List<Odeme> taksitler = _odemeRepo.Bul(o => o.PoliceId == police.Id);
        if (taksitler.Count == 0) return; // Taksit planı henüz yok

        List<Odeme> odenmemis = taksitler.Where(o => !o.OdendiMi).OrderBy(o => o.TaksitNo).ToList();
        decimal odenen = taksitler.Where(o => o.OdendiMi).Sum(o => o.Tutar);
        decimal kalan = police.Prim - odenen;

        if (odenmemis.Count == 0 || kalan <= 0)
        {
            decimal yeniPrim = police.Prim;
            Repo.DegisiklikleriGeriAl();
            throw new IsKuraliException(
                $"Bu değişiklikle prim {yeniPrim:n2} TL oluyor, ama poliçenin {odenen:n2} TL'lik taksiti ödenmiş. " +
                "Kalan taksitlere bölünecek tutar olmadığı için değişiklik kaydedilmedi.");
        }

        decimal pay = Math.Round(kalan / odenmemis.Count, 2);
        foreach (Odeme taksit in odenmemis)
            taksit.Tutar = pay;
        odenmemis[^1].Tutar = kalan - pay * (odenmemis.Count - 1); // Kuruş farkı son taksitte
    }

    protected override void Dogrula(Police police, List<string> hatalar)
    {
        if (_musteriRepo.IdIleGetir(police.MusteriId) is null)
            hatalar.Add("Poliçe için müşteri seçilmeli.");

        if (police.BitisTarihi <= police.BaslangicTarihi)
            hatalar.Add("Bitiş tarihi başlangıç tarihinden sonra olmalı.");

        if (Repo.Bul(p => p.PoliceNo == police.PoliceNo && p.Id != police.Id).Count > 0)
            hatalar.Add("Bu poliçe numarası zaten kullanılıyor.");

        // Türe özel kurallar: "is" ile nesnenin gerçek tipine bakılır.
        switch (police)
        {
            case AracPolicesi aracPolicesi:
                Arac? arac = _aracRepo.IdIleGetir(aracPolicesi.AracId);
                if (arac is null)
                    hatalar.Add("Kasko/Trafik poliçesi için araç seçilmeli.");
                else if (arac.MusteriId != police.MusteriId)
                    hatalar.Add("Seçilen araç bu müşteriye ait değil.");
                if (aracPolicesi.HasarsizlikKademesi is < 0 or > 5)
                    hatalar.Add("Hasarsızlık kademesi 0 ile 5 arasında olmalı.");
                break;

            case KonutPolicesi konut:
                if (konut.Metrekare is < 10 or > 10_000)
                    hatalar.Add("Metrekare 10 ile 10.000 arasında olmalı.");
                if (konut.BinaYasi is < 0 or > 200)
                    hatalar.Add("Bina yaşı 0 ile 200 arasında olmalı.");
                if (konut.DepremBolgesi is < 1 or > 5)
                    hatalar.Add("Deprem bölgesi 1 ile 5 arasında olmalı.");
                break;

            case SaglikPolicesi saglik:
                if (saglik.SigortaliYasi is < 0 or > 120)
                    hatalar.Add("Sigortalı yaşı 0 ile 120 arasında olmalı.");
                break;
        }
    }

    protected override void SilmeKontrolu(Police police)
    {
        if (_odemeRepo.Bul(o => o.PoliceId == police.Id && o.OdendiMi).Count > 0)
            throw new IsKuraliException(
                $"{police.PoliceNo} numaralı poliçenin ödenmiş taksiti var, silinemez. Bunun yerine poliçeyi iptal edin.");
    }

    /// <summary>Kasko/Trafik priminde araç bilgisi gerektiği için aracı yükler.</summary>
    private void AraciYukle(Police police)
    {
        // Araç hiç yüklenmemişse veya düzenlemede başka bir araç seçildiyse doğru aracı yükle.
        if (police is AracPolicesi aracPolicesi &&
            (aracPolicesi.Arac is null || aracPolicesi.Arac.Id != aracPolicesi.AracId))
            aracPolicesi.Arac = _aracRepo.IdIleGetir(aracPolicesi.AracId);
    }

    /// <summary>Örnek: KSK-2026-0002 (türün kısaltması - yıl - sıra no)</summary>
    private string PoliceNoUret(Police police)
    {
        string kisaltma = police switch
        {
            KaskoPolicesi => "KSK",
            TrafikPolicesi => "TRF",
            KonutPolicesi => "KNT",
            SaglikPolicesi => "SGL",
            _ => "POL"
        };
        string onEk = $"{kisaltma}-{police.BaslangicTarihi.Year}-";

        int sonSira = Repo.Bul(p => p.PoliceNo.StartsWith(onEk))
            .Select(p => int.TryParse(p.PoliceNo[onEk.Length..], out int no) ? no : 0)
            .DefaultIfEmpty(0)
            .Max();

        return $"{onEk}{sonSira + 1:D4}";
    }
}
