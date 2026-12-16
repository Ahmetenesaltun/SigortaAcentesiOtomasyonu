using SigortaPro.Business.Exceptions;
using SigortaPro.Business.Yardimcilar;
using SigortaPro.DataAccess.Repositories;
using SigortaPro.Entities;

namespace SigortaPro.Business.Servisler;

/// <summary>Personel ve giriş (login) işlemleri.</summary>
public class PersonelServisi : ServisTemeli<Personel>
{
    public PersonelServisi(IRepository<Personel> repo, Oturum oturum) : base(repo, oturum)
    {
    }

    protected override string KayitAdi => "Personel";

    /// <summary>Kullanıcı adı ve şifre doğruysa personeli döndürür, değilse hata fırlatır.</summary>
    public Personel GirisYap(string kullaniciAdi, string sifre)
    {
        var hatalar = new List<string>();
        if (string.IsNullOrWhiteSpace(kullaniciAdi)) hatalar.Add("Kullanıcı adı girilmeli.");
        if (string.IsNullOrWhiteSpace(sifre)) hatalar.Add("Şifre girilmeli.");
        if (hatalar.Count > 0) throw new DogrulamaException(hatalar);

        Personel? personel = Repo.Bul(p => p.KullaniciAdi == kullaniciAdi.Trim()).FirstOrDefault();

        // Güvenlik: hangisinin yanlış olduğunu söylemiyoruz.
        if (personel is null || !SifreYardimcisi.Dogrula(sifre, personel.SifreHash))
            throw new IsKuraliException("Kullanıcı adı veya şifre hatalı.");

        Oturum.Ac(personel);
        return personel;
    }

    protected override void Dogrula(Personel personel, List<string> hatalar)
    {
        KisiKurallari.Dogrula(personel, hatalar);

        if (string.IsNullOrWhiteSpace(personel.KullaniciAdi))
            hatalar.Add("Kullanıcı adı boş bırakılamaz.");
        else if (Repo.Bul(p => p.KullaniciAdi == personel.KullaniciAdi && p.Id != personel.Id).Count > 0)
            hatalar.Add("Bu kullanıcı adı zaten alınmış.");

        if (string.IsNullOrWhiteSpace(personel.SifreHash))
            hatalar.Add("Şifre belirlenmeli.");
    }
}
