using Microsoft.EntityFrameworkCore;
using SigortaPro.Business.Exceptions;
using SigortaPro.DataAccess.Repositories;

namespace SigortaPro.Business.Servisler;

/// <summary>
/// Tüm servislerin generic, soyut temel sınıfı.
/// Ekle/Güncelle/Sil akışı burada BİR KEZ yazılır:
///   1) Dogrula()  -> her alt servis kendi kurallarını override eder (çok biçimlilik)
///   2) Repository ile kaydet
///   3) Veritabanı hatası olursa anlamlı bir IsKuraliException'a çevir
/// </summary>
public abstract class ServisTemeli<T> where T : class
{
    protected readonly IRepository<T> Repo;
    protected readonly Oturum Oturum;

    protected ServisTemeli(IRepository<T> repo, Oturum oturum)
    {
        Repo = repo;
        Oturum = oturum;
    }

    /// <summary>Hata mesajlarında kullanılacak kayıt adı (ör. "müşteri").</summary>
    protected abstract string KayitAdi { get; }

    /// <summary>Alt sınıf hataları listeye ekler; liste boş değilse kayıt yapılmaz.</summary>
    protected abstract void Dogrula(T entity, List<string> hatalar);

    /// <summary>Silmeden önce iş kuralı kontrolü (varsayılan: kontrol yok).</summary>
    protected virtual void SilmeKontrolu(T entity)
    {
    }

    public virtual List<T> Listele() => Repo.TumunuGetir();

    public T Getir(int id) =>
        Repo.IdIleGetir(id) ?? throw new KayitBulunamadiException(KayitAdi, id);

    public virtual void Ekle(T entity)
    {
        DogrulaVeFirlat(entity);
        Calistir(() => Repo.Ekle(entity));
    }

    public virtual void Guncelle(T entity)
    {
        DogrulaVeFirlat(entity);
        Calistir(() => Repo.Guncelle(entity));
    }

    public virtual void Sil(int id)
    {
        // Rol kuralı: kayıt silme yetkisi sadece yöneticidedir.
        if (!Oturum.YoneticiMi)
            throw new IsKuraliException("Kayıt silme yetkisi sadece yöneticidedir.");

        T entity = Getir(id);
        SilmeKontrolu(entity);
        Calistir(() => Repo.Sil(entity));
    }

    protected void DogrulaVeFirlat(T entity)
    {
        var hatalar = new List<string>();
        Dogrula(entity, hatalar);
        if (hatalar.Count > 0)
        {
            // Düzenlenen kaydın bellekte değişen alanlarını eski haline döndür;
            // yoksa hatalı değerler sonraki bir kaydetmede veritabanına gidebilir.
            Repo.DegisiklikleriGeriAl();
            throw new DogrulamaException(hatalar);
        }
    }

    /// <summary>Veritabanı işlemini çalıştırır, hata olursa geri alıp anlaşılır mesaj verir.</summary>
    protected void Calistir(Action islem)
    {
        try
        {
            islem();
        }
        catch (DbUpdateException ex)
        {
            Repo.DegisiklikleriGeriAl();
            throw new IsKuraliException(
                $"{KayitAdi} kaydı veritabanına yazılamadı. " +
                "Aynı bilgilerle başka bir kayıt olabilir veya bu kayda bağlı başka kayıtlar bulunuyor.", ex);
        }
    }
}
