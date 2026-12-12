using SigortaPro.Entities.Enums;

namespace SigortaPro.Entities;

/// <summary>Sisteme giriş yapan acente çalışanı. Kisi sınıfından kalıtım alır.</summary>
public class Personel : Kisi
{
    public string KullaniciAdi { get; set; } = string.Empty;

    // Şifrenin kendisi değil, özeti (hash) saklanır.
    public string SifreHash { get; set; } = string.Empty;

    public Rol Rol { get; set; } = Rol.Personel;

    public bool YoneticiMi => Rol == Rol.Yonetici;
}
