using SigortaPro.Entities;

namespace SigortaPro.Business.Servisler;

/// <summary>
/// O an sisteme giriş yapmış personeli tutar.
/// Servisler yetki kontrolünü (ör. silme sadece yönetici) buradan yapar.
/// </summary>
public sealed class Oturum
{
    public Personel? Kullanici { get; private set; }

    public bool AcikMi => Kullanici is not null;
    public bool YoneticiMi => Kullanici?.YoneticiMi == true;

    // internal: sadece iş katmanı (PersonelServisi.GirisYap) oturum açabilir.
    internal void Ac(Personel personel) => Kullanici = personel;

    public void Kapat() => Kullanici = null;
}
