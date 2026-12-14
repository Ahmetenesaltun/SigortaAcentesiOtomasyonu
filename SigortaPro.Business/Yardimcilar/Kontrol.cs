using System.Text.RegularExpressions;

namespace SigortaPro.Business.Yardimcilar;

/// <summary>
/// Sık kullanılan format kontrolleri. Static sınıf: nesne oluşturmadan
/// Kontrol.TcGecerliMi("...") şeklinde çağrılır.
/// </summary>
public static class Kontrol
{
    /// <summary>
    /// TC Kimlik No algoritması:
    /// 11 hane, ilk hane 0 olamaz,
    /// 10. hane = ((1,3,5,7,9. haneler toplamı x 7) - (2,4,6,8. haneler toplamı)) mod 10,
    /// 11. hane = ilk 10 hanenin toplamı mod 10.
    /// </summary>
    public static bool TcGecerliMi(string? tc)
    {
        if (string.IsNullOrWhiteSpace(tc) || tc.Length != 11 || !tc.All(char.IsDigit) || tc[0] == '0')
            return false;

        int[] h = tc.Select(c => c - '0').ToArray();
        int tekler = h[0] + h[2] + h[4] + h[6] + h[8];
        int ciftler = h[1] + h[3] + h[5] + h[7];
        int onuncu = ((tekler * 7) - ciftler) % 10;
        if (onuncu < 0) onuncu += 10;
        int onbirinci = h.Take(10).Sum() % 10;

        return h[9] == onuncu && h[10] == onbirinci;
    }

    /// <summary>05XXXXXXXXX biçiminde 11 haneli cep telefonu.</summary>
    public static bool TelefonGecerliMi(string? telefon) =>
        !string.IsNullOrWhiteSpace(telefon) && Regex.IsMatch(telefon, @"^05\d{9}$");

    public static bool EpostaGecerliMi(string? eposta) =>
        !string.IsNullOrWhiteSpace(eposta) && Regex.IsMatch(eposta, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");

    /// <summary>Türk plakası: 01-81 il kodu + 1-3 harf + 2-4 rakam (boşluksuz, büyük harf).</summary>
    public static bool PlakaGecerliMi(string? plaka)
    {
        if (string.IsNullOrWhiteSpace(plaka)) return false;
        var eslesme = Regex.Match(plaka, @"^(\d{2})[A-Z]{1,3}\d{2,4}$");
        return eslesme.Success && int.Parse(eslesme.Groups[1].Value) is >= 1 and <= 81;
    }

    /// <summary>Plakadaki boşlukları siler ve büyük harfe çevirir: "34 abc 123" -> "34ABC123"</summary>
    public static string PlakaDuzenle(string? plaka) =>
        (plaka ?? string.Empty).Replace(" ", "").ToUpper(new System.Globalization.CultureInfo("tr-TR"));
}
