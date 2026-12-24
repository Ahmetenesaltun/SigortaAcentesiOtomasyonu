using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using SigortaPro.Business.Servisler;
using SigortaPro.Business.YapayZeka;
using SigortaPro.Entities;
using SigortaPro.Entities.Enums;
using SigortaPro.UI.Yardimcilar;

namespace SigortaPro.UI.Formlar;

/// <summary>
/// Hasar dosyaları listesi. Her dosyanın poliçe numarası ve müşterisi de görünür
/// (HasarDosyasi -> Police -> Musteri ilişkisi).
/// </summary>
public partial class HasarListeForm : XtraForm
{
    private readonly HasarServisi _hasarServisi;
    private readonly PoliceServisi _policeServisi;

    public HasarListeForm(HasarServisi hasarServisi, PoliceServisi policeServisi, bool silmeYetkisiVar)
    {
        InitializeComponent();
        _hasarServisi = hasarServisi;
        _policeServisi = policeServisi;

        btnSil.Enabled = silmeYetkisiVar;
        EnumMetinleri.HasarDurumlariniDoldur(repoDurum);
        EnumMetinleri.RiskSeviyeleriniDoldur(repoRisk);

        Listele();

        // Yerel yapay zeka modelini arka planda belleğe yükle; ekran bunu beklemeden açılır.
        _ = _hasarServisi.YapayZekayiHazirlaAsync();
    }

    private void Listele(int? secilecekId = null)
    {
        try
        {
            gridHasarlar.DataSource = _hasarServisi.Listele().OrderByDescending(h => h.Tarih).ToList();

            if (secilecekId is int id)
            {
                int satir = gridViewHasarlar.LocateByValue(nameof(HasarDosyasi.Id), id);
                if (satir >= 0) gridViewHasarlar.FocusedRowHandle = satir;
            }
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }

    private HasarDosyasi? SeciliHasar => gridViewHasarlar.GetFocusedRow() as HasarDosyasi;

    private void btnYeni_Click(object sender, EventArgs e)
    {
        using var form = new HasarDuzenleForm(_hasarServisi, _policeServisi, null);
        if (form.ShowDialog(this) == DialogResult.OK)
            Listele(form.KaydedilenHasar?.Id);
    }

    private void btnDuzenle_Click(object sender, EventArgs e) => SeciliyiDuzenle();

    private void gridViewHasarlar_DoubleClick(object sender, EventArgs e)
    {
        if (btnDuzenle.Enabled) SeciliyiDuzenle(); // Analiz sürerken düzenleme kapalı
    }

    private void SeciliyiDuzenle()
    {
        HasarDosyasi? hasar = SeciliHasar;
        if (hasar is null)
        {
            Mesaj.Bilgi("Lütfen düzenlemek için bir hasar dosyası seçin.");
            return;
        }

        using var form = new HasarDuzenleForm(_hasarServisi, _policeServisi, hasar);
        form.ShowDialog(this);
        Listele(hasar.Id);
    }

    private void btnSil_Click(object sender, EventArgs e)
    {
        HasarDosyasi? hasar = SeciliHasar;
        if (hasar is null)
        {
            Mesaj.Bilgi("Lütfen silmek için bir hasar dosyası seçin.");
            return;
        }

        if (!Mesaj.Onay($"{hasar.Police?.PoliceNo} poliçesine ait {hasar.Tarih:dd.MM.yyyy} tarihli hasar dosyası silinecek. Emin misiniz?"))
            return;

        try
        {
            _hasarServisi.Sil(hasar.Id);
            Listele();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }

    /// <summary>
    /// Seçili hasar dosyasını Gemini'ye gönderir. "async" olduğu için yanıt beklenirken
    /// pencere donmaz; aynı dosya iki kez gönderilmesin diye buton geçici olarak kapatılır.
    /// </summary>
    private async void btnAnaliz_Click(object sender, EventArgs e)
    {
        HasarDosyasi? hasar = SeciliHasar;
        if (hasar is null)
        {
            Mesaj.Bilgi("Lütfen analiz için bir hasar dosyası seçin.");
            return;
        }

        if (hasar.YapayZekaOzeti is not null &&
            !Mesaj.Onay("Bu dosya daha önce analiz edilmiş. Yeniden analiz edilsin mi?"))
            return;

        // Analiz sürerken aynı dosya silinmesin veya değiştirilmesin.
        bool silmeAcik = btnSil.Enabled;
        btnSil.Enabled = btnDuzenle.Enabled = btnAnaliz.Enabled = false;
        btnAnaliz.Text = "Analiz ediliyor...";
        UseWaitCursor = true;
        try
        {
            HasarAnalizi analiz = await _hasarServisi.AnalizEtAsync(hasar.Id);
            if (IsDisposed) return; // Beklerken sekme kapatıldı: sonuç kaydedildi, gösterilecek ekran yok.
            Listele(hasar.Id);
            Mesaj.Bilgi($"Risk seviyesi: {RiskMetni(analiz.Risk)}{Environment.NewLine}{Environment.NewLine}" +
                        $"{analiz.Ozet}{Environment.NewLine}{Environment.NewLine}Analizi yapan: {analiz.Kaynak}");
        }
        catch (Exception ex)
        {
            if (!IsDisposed) Mesaj.Hata(ex);
        }
        finally
        {
            if (!IsDisposed)
            {
                UseWaitCursor = false;
                btnAnaliz.Text = "Yapay Zeka ile Analiz Et";
                btnAnaliz.Enabled = btnDuzenle.Enabled = true;
                btnSil.Enabled = silmeAcik;
            }
        }
    }

    private static string RiskMetni(RiskSeviyesi risk) => risk switch
    {
        RiskSeviyesi.Dusuk => "Düşük",
        RiskSeviyesi.Orta => "Orta",
        _ => "Yüksek"
    };

    /// <summary>Risk hücresini seviyesine göre renklendirir (yeşil / turuncu / kırmızı).</summary>
    private void gridViewHasarlar_RowCellStyle(object sender, RowCellStyleEventArgs e)
    {
        if (e.Column != colRisk || e.CellValue is not RiskSeviyesi risk) return;

        e.Appearance.ForeColor = risk switch
        {
            RiskSeviyesi.Dusuk => Color.SeaGreen,
            RiskSeviyesi.Orta => Color.DarkOrange,
            _ => Color.Firebrick
        };
        e.Appearance.FontStyleDelta = FontStyle.Bold;
    }

    private void btnYenile_Click(object sender, EventArgs e) => Listele(SeciliHasar?.Id);

    /// <summary>Listeyi Excel dosyasına aktarır (veri SQL Server'da kalır).</summary>
    private void btnExcel_Click(object sender, EventArgs e) => ExcelAktarici.Aktar(gridHasarlar, "HasarDosyalari");
}
