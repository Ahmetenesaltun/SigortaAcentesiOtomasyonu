using System.Diagnostics;
using System.IO;
using DevExpress.XtraGrid;
using DevExpress.XtraPrinting;

namespace SigortaPro.UI.Yardimcilar;

/// <summary>
/// Ekrandaki listeyi (GridControl) bir Excel dosyasına (.xlsx) kopyalar.
/// Veriler SQL Server'da kalır; program bu dosyayı bir daha okumaz, sadece dışa aktarır.
/// Tüm listeler aynı metodu kullandığı için kod bir kez yazıldı.
/// </summary>
internal static class ExcelAktarici
{
    public static void Aktar(GridControl grid, string dosyaAdi)
    {
        if (grid.MainView.RowCount == 0)
        {
            Mesaj.Bilgi("Aktarılacak kayıt yok.");
            return;
        }

        // Windows'un kendi penceresi kullanılır: düğmeleri Windows'un dilinde (Türkçe) gelir.
        using var dialog = new SaveFileDialog
        {
            Title = "Excel'e Aktar",
            Filter = "Excel dosyası (*.xlsx)|*.xlsx",
            FileName = $"{dosyaAdi}_{DateTime.Now:yyyy-MM-dd}.xlsx",
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
        };
        if (dialog.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        try
        {
            // Grid'deki sütunlar, sıralama, filtre ve biçimler (ör. para birimi) olduğu gibi aktarılır.
            var secenekler = new XlsxExportOptionsEx();
            // Onay kutusu sütunları (Ödendi, Gecikmiş) Excel'de TRUE/FALSE yerine Evet/Hayır yazılsın.
            secenekler.CustomizeCell += e =>
            {
                if (e.Value is bool deger)
                {
                    e.Value = deger ? "Evet" : "Hayır";
                    e.Handled = true;
                }
            };
            grid.ExportToXlsx(dialog.FileName, secenekler);
        }
        catch (IOException)
        {
            Mesaj.Bilgi("Dosya kaydedilemedi. Aynı adlı dosya Excel'de açıksa kapatıp tekrar deneyin.");
            return;
        }

        if (Mesaj.Onay($"Liste Excel dosyasına aktarıldı:{Environment.NewLine}{dialog.FileName}{Environment.NewLine}{Environment.NewLine}Dosya açılsın mı?"))
        {
            Process.Start(new ProcessStartInfo(dialog.FileName) { UseShellExecute = true });
        }
    }
}
