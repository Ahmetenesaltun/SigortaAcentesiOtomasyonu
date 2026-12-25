using DevExpress.Images;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraReports.UI;
using SigortaPro.Business.Servisler;
using SigortaPro.Entities;
using SigortaPro.Entities.Enums;
using SigortaPro.UI.Raporlar;
using SigortaPro.UI.Yardimcilar;

namespace SigortaPro.UI.Formlar;

/// <summary>
/// Uygulamanın ana penceresi: üstte Ribbon menü, altta durum çubuğu.
/// Müşteri, poliçe, ödeme ve hasar ekranları bu formun içinde sekme olarak açılacak.
/// </summary>
public partial class AnaForm : RibbonForm
{
    private readonly ServisFabrikasi _servisler;
    private readonly Personel _personel;

    /// <summary>"Oturumu Kapat" ile kapandıysa true: Program.cs giriş ekranını tekrar açar.</summary>
    public bool OturumKapatildi { get; private set; }

    public AnaForm(ServisFabrikasi servisler, Personel personel)
    {
        InitializeComponent();
        IconOptions.Icon = Simge.Uygulama; // başlık çubuğundaki simge
        _servisler = servisler;
        _personel = personel;

        IkonlariYukle();

        string rolAdi = personel.YoneticiMi ? "Yönetici" : "Personel";
        lblKullanici.Caption = $"Kullanıcı: {personel.AdSoyad} ({rolAdi})";
        lblTarih.Caption = DateTime.Today.ToString("dd MMMM yyyy, dddd");

        // Giriş yapınca ilk olarak gösterge paneli açılır.
        Shown += (_, _) => FormuAc(() => new DashboardForm(_servisler.Ozet));
    }

    /// <summary>DevExpress'in hazır SVG ikonlarını Ribbon butonlarına yerleştirir.</summary>
    private void IkonlariYukle()
    {
        var ikonlar = ImageResourceCache.Default;
        btnMusteriler.ImageOptions.SvgImage = ikonlar.GetSvgImage("svgimages/business%20objects/bo_customer.svg");
        btnAraclar.ImageOptions.SvgImage = ikonlar.GetSvgImage("svgimages/icon%20builder/travel_car.svg");
        btnPoliceler.ImageOptions.SvgImage = ikonlar.GetSvgImage("svgimages/business%20objects/bo_contract.svg");
        btnPoliceYenileme.ImageOptions.SvgImage = ikonlar.GetSvgImage("svgimages/xaf/action_refresh.svg");
        btnOdemeler.ImageOptions.SvgImage = ikonlar.GetSvgImage("svgimages/outlook%20inspired/payment.svg");
        btnHasarlar.ImageOptions.SvgImage = ikonlar.GetSvgImage("svgimages/business%20objects/bo_attention.svg");
        btnPoliceRaporu.ImageOptions.SvgImage = ikonlar.GetSvgImage("svgimages/business%20objects/bo_report.svg");
        btnDashboard.ImageOptions.SvgImage = ikonlar.GetSvgImage("svgimages/chart/chart.svg")
            ?? ikonlar.GetSvgImage("svgimages/business%20objects/bo_kpi_definition.svg");
        btnOturumuKapat.ImageOptions.SvgImage = ikonlar.GetSvgImage("svgimages/xaf/action_exit.svg");
    }

    /// <summary>
    /// Generic metot: T türündeki ekran zaten açıksa o sekmeyi öne getirir,
    /// açık değilse yeni oluşturup ana formun içinde sekme olarak açar.
    /// </summary>
    private void FormuAc<T>(Func<T> olustur) where T : Form
    {
        T? acikForm = MdiChildren.OfType<T>().FirstOrDefault();
        if (acikForm is not null)
        {
            acikForm.Activate();
            return;
        }

        try
        {
            T form = olustur();
            form.MdiParent = this;
            form.Show();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }

    private void btnMusteriler_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
    {
        FormuAc(() => new MusteriListeForm(_servisler.Musteri, _personel.YoneticiMi));
    }

    private void btnAraclar_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
    {
        FormuAc(() => new AracListeForm(_servisler.Arac, _servisler.Musteri, _personel.YoneticiMi));
    }

    private void btnPoliceler_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
    {
        FormuAc(() => new PoliceListeForm(_servisler.Police, _servisler.Musteri, _servisler.Arac, _personel.YoneticiMi));
    }

    private void btnPoliceYenileme_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
    {
        FormuAc(() => new PoliceYenilemeForm(_servisler.Police));
    }

    private void btnOdemeler_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
    {
        FormuAc(() => new OdemeForm(_servisler.Odeme, _servisler.Police, _personel.YoneticiMi));
    }

    private void btnDashboard_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
    {
        FormuAc(() => new DashboardForm(_servisler.Ozet));
    }

    private void btnHasarlar_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
    {
        FormuAc(() => new HasarListeForm(_servisler.Hasar, _servisler.Police, _personel.YoneticiMi));
    }

    /// <summary>
    /// Poliçeleri rapor satırlarına çevirir (LINQ ile türe ve numaraya göre sıralar)
    /// ve XtraReports önizleme penceresini açar. Önizlemeden PDF olarak kaydedilebilir.
    /// </summary>
    private void btnPoliceRaporu_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
    {
        try
        {
            List<PoliceRaporSatiri> satirlar = _servisler.Police.Listele()
                .OrderBy(p => p.PoliceTuru).ThenBy(p => p.PoliceNo)
                .Select(p => new PoliceRaporSatiri(
                    p.PoliceNo, p.PoliceTuru, p.Musteri?.AdSoyad ?? "", PoliceListeForm.DetayMetni(p),
                    p.BaslangicTarihi, p.BitisTarihi, DurumMetni(p.Durum), p.Prim))
                .ToList();

            if (satirlar.Count == 0)
            {
                Mesaj.Bilgi("Raporlanacak poliçe yok.");
                return;
            }

            using var rapor = new PoliceRaporu(satirlar, _personel.AdSoyad);
            using var onizleme = new ReportPrintTool(rapor);
            onizleme.ShowRibbonPreviewDialog();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }

    private static string DurumMetni(PoliceDurumu durum) => durum switch
    {
        PoliceDurumu.Aktif => "Aktif",
        PoliceDurumu.SuresiDoldu => "Süresi Doldu",
        _ => "İptal Edildi"
    };

    private void btnOturumuKapat_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
    {
        if (Mesaj.Onay("Oturumu kapatmak istediğinize emin misiniz?"))
        {
            _servisler.Oturum.Kapat();
            OturumKapatildi = true;
            Close();
        }
    }
}
