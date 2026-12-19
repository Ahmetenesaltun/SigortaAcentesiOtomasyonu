using DevExpress.XtraEditors;
using SigortaPro.Business.Exceptions;

namespace SigortaPro.UI.Yardimcilar;

/// <summary>
/// Tüm formlarda kullanılan DevExpress mesaj kutuları.
/// Hata gösterimi tek yerde toplandığı için her formda aynı görünür.
/// </summary>
internal static class Mesaj
{
    /// <summary>
    /// Bizim fırlattığımız hatalar (SigortaProException) uyarı olarak, kendi başlığıyla gösterilir.
    /// Beklenmeyen hatalar (ör. veritabanı kapalı) kırmızı hata olarak gösterilir.
    /// </summary>
    public static void Hata(Exception ex)
    {
        if (ex is SigortaProException ozelHata)
        {
            XtraMessageBox.Show(ozelHata.Message, ozelHata.Baslik,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        else
        {
            XtraMessageBox.Show("Beklenmeyen bir hata oluştu:" + Environment.NewLine + ex.Message,
                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    public static void Bilgi(string mesaj) =>
        XtraMessageBox.Show(Satirla(mesaj), "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

    /// <summary>
    /// Uzun satırları kelime sınırından böler; yoksa mesaj kutusu ekranın tamamı kadar genişliyor
    /// (ör. yapay zeka özeti tek uzun satır olarak geliyor).
    /// </summary>
    private static string Satirla(string metin, int enFazlaKarakter = 90)
    {
        var sonuc = new System.Text.StringBuilder();
        foreach (string satir in metin.Split(Environment.NewLine))
        {
            int uzunluk = 0;
            foreach (string kelime in satir.Split(' '))
            {
                if (uzunluk > 0 && uzunluk + 1 + kelime.Length > enFazlaKarakter)
                {
                    sonuc.Append(Environment.NewLine);
                    uzunluk = 0;
                }
                else if (uzunluk > 0)
                {
                    sonuc.Append(' ');
                    uzunluk++;
                }
                sonuc.Append(kelime);
                uzunluk += kelime.Length;
            }
            sonuc.Append(Environment.NewLine);
        }
        return sonuc.ToString().TrimEnd();
    }

    /// <summary>Evet/Hayır sorusu sorar; Evet'e basılırsa true döner.</summary>
    public static bool Onay(string soru) =>
        XtraMessageBox.Show(soru, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
}
