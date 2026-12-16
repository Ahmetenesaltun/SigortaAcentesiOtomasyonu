using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using SigortaPro.Business.Servisler;
using SigortaPro.UI.Formlar;
using SigortaPro.UI.Yardimcilar;

namespace SigortaPro.UI
{
    internal static class Program
    {
        /// <summary>
        /// Uygulamanın giriş noktası:
        /// 1) Görünümü ayarla  2) Veritabanına bağlan  3) Giriş ekranı  4) Ana form
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI); // DevExpress tema
            DevExpress.XtraEditors.Controls.Localizer.Active = new TurkceLocalizer(); // Evet/Hayır/Tamam
            DevExpress.XtraGrid.Localization.GridLocalizer.Active = new TurkceGridLocalizer(); // Ara/Temizle

            // Hiçbir formda yakalanmayan bir hata olursa program çökmek yerine mesaj gösterir.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (_, e) => Mesaj.Hata(e.Exception);

            ServisFabrikasi servisler;
            try
            {
                servisler = new ServisFabrikasi();
                if (!servisler.BaglantiVarMi())
                    throw new InvalidOperationException("Veritabanı sunucusuna ulaşılamadı.");
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    "Veritabanına bağlanılamadı. appsettings.json dosyasını ve LocalDB'nin kurulu olduğunu kontrol edin."
                    + Environment.NewLine + Environment.NewLine + ex.Message,
                    "Bağlantı hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (servisler)
            {
                // "Oturumu Kapat" denirse döngü başa döner ve giriş ekranı tekrar açılır.
                while (true)
                {
                    using var giris = new GirisForm(servisler.Personel);
                    if (giris.ShowDialog() != DialogResult.OK)
                        break;

                    using var anaForm = new AnaForm(servisler, giris.GirisYapanPersonel!);
                    Application.Run(anaForm);

                    if (!anaForm.OturumKapatildi)
                        break;
                }
            }
        }
    }
}
