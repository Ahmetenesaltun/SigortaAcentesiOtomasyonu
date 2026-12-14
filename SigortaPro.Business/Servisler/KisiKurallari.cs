using SigortaPro.Business.Yardimcilar;
using SigortaPro.Entities;

namespace SigortaPro.Business.Servisler;

/// <summary>
/// Müşteri ve Personel'in ortak (Kisi'den gelen) alanlarının kontrolü.
/// Parametre tipi "Kisi" olduğu için hem Musteri hem Personel nesnesi verilebilir (çok biçimlilik).
/// </summary>
internal static class KisiKurallari
{
    public static void Dogrula(Kisi kisi, List<string> hatalar)
    {
        if (string.IsNullOrWhiteSpace(kisi.Ad)) hatalar.Add("Ad boş bırakılamaz.");
        else if (kisi.Ad.Length > 50) hatalar.Add("Ad en fazla 50 karakter olabilir.");

        if (string.IsNullOrWhiteSpace(kisi.Soyad)) hatalar.Add("Soyad boş bırakılamaz.");
        else if (kisi.Soyad.Length > 50) hatalar.Add("Soyad en fazla 50 karakter olabilir.");

        if (!Kontrol.TcGecerliMi(kisi.TcKimlikNo))
            hatalar.Add("TC Kimlik No geçersiz (11 haneli, algoritmaya uygun olmalı).");

        if (!Kontrol.TelefonGecerliMi(kisi.Telefon))
            hatalar.Add("Telefon 05XXXXXXXXX biçiminde 11 haneli olmalı.");

        // E-posta zorunlu değil; ama yazıldıysa geçerli olmalı.
        if (!string.IsNullOrWhiteSpace(kisi.Eposta) && !Kontrol.EpostaGecerliMi(kisi.Eposta))
            hatalar.Add("E-posta adresi geçersiz.");
    }
}
