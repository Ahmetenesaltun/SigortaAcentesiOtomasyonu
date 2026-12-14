using System.Security.Cryptography;
using System.Text;

namespace SigortaPro.Business.Yardimcilar;

/// <summary>
/// Şifreler veritabanında açık halde değil, SHA-256 özeti (hash) olarak tutulur.
/// Girişte kullanıcının yazdığı şifrenin özeti alınıp kayıtlı özetle karşılaştırılır.
/// </summary>
public static class SifreYardimcisi
{
    public static string Hashle(string sifre)
    {
        byte[] ozet = SHA256.HashData(Encoding.UTF8.GetBytes(sifre));
        return Convert.ToHexString(ozet); // 64 karakterlik büyük harf onaltılık metin
    }

    public static bool Dogrula(string sifre, string kayitliHash) =>
        string.Equals(Hashle(sifre), kayitliHash, StringComparison.OrdinalIgnoreCase);
}
