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
        /// 1) Görünümü ayarla  2) Veritabanını hazırla (yoksa oluştur)  3) Giriş ekranı  4) Ana form
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Tek kopya kuralı: program zaten açıksa ikinci kopya açılmaz, açık olan öne getirilir.
            // (Kısayola birkaç kez tıklanınca kopyalar aynı anda veritabanına bağlanmaya çalışıp hata veriyordu.)
            using var tekKopya = new Mutex(true, "SigortaPro_TekKopya", out bool ilkKopya);
            if (!ilkKopya)
            {
                AcikKopyayiOneGetir();
                return;
            }

            ApplicationConfiguration.Initialize();
            // Bütün ekranların yazı tipi tek yerden: varsayılan 8,25 punto projeksiyonda küçük kalıyordu.
            WindowsFormsSettings.DefaultFont = new Font("Tahoma", 10F);
            UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI); // DevExpress tema
            DevExpress.XtraEditors.Controls.Localizer.Active = new TurkceLocalizer(); // Evet/Hayır/Tamam
            DevExpress.XtraGrid.Localization.GridLocalizer.Active = new TurkceGridLocalizer(); // Ara/Temizle
            DevExpress.XtraPrinting.Localization.PreviewLocalizer.Active = new TurkceOnizlemeLocalizer(); // Rapor önizleme

            // Hiçbir formda yakalanmayan bir hata olursa program çökmek yerine mesaj gösterir.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (_, e) => Mesaj.Hata(e.Exception);

            ServisFabrikasi servisler;
            try
            {
                servisler = new ServisFabrikasi();
                servisler.VeritabaniniHazirla(); // İlk açılışta veritabanını ve demo verilerini oluşturur
            }
            catch (Exception ex)
            {
                // LocalDB, yönetici olarak açılan programlarda sık sık başlatılamıyor; kullanıcıya bunu söyle.
                bool yonetici = new System.Security.Principal.WindowsPrincipal(
                        System.Security.Principal.WindowsIdentity.GetCurrent())
                    .IsInRole(System.Security.Principal.WindowsBuiltInRole.Administrator);
                string ipucu = yonetici
                    ? "Program yönetici olarak açılmış. Lütfen kapatıp normal çift tıklamayla açın." + Environment.NewLine + Environment.NewLine
                    : string.Empty;
                XtraMessageBox.Show(
                    ipucu + "Veritabanına bağlanılamadı. SQL Server Express LocalDB'nin kurulu olduğunu ve appsettings.json dosyasını kontrol edin."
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

        /// <summary>Zaten çalışan SigortaPro penceresini bulup simge durumundaysa açar ve öne getirir.</summary>
        private static void AcikKopyayiOneGetir()
        {
            using var bu = System.Diagnostics.Process.GetCurrentProcess();
            var acik = System.Diagnostics.Process.GetProcessesByName(bu.ProcessName)
                .FirstOrDefault(p => p.Id != bu.Id && p.MainWindowHandle != IntPtr.Zero);
            if (acik is null) return;
            // Sadece simge durumundaysa geri aç; aksi halde tam ekran pencere küçülürdü.
            if (IsIconic(acik.MainWindowHandle))
                ShowWindow(acik.MainWindowHandle, 9); // 9 = SW_RESTORE
            SetForegroundWindow(acik.MainWindowHandle);
        }

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool IsIconic(IntPtr hWnd);

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);
    }
}
