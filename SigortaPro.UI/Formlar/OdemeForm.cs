using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using SigortaPro.Business.Servisler;
using SigortaPro.Entities;
using SigortaPro.UI.Yardimcilar;

namespace SigortaPro.UI.Formlar;

/// <summary>
/// Ödeme/taksit ekranı: poliçe seçilir, taksit planı oluşturulur, taksitler ödenir.
/// Vadesi geçmiş taksitler kırmızı, ödenmiş taksitler yeşil görünür.
/// </summary>
public partial class OdemeForm : XtraForm
{
    private readonly OdemeServisi _odemeServisi;
    private readonly PoliceServisi _policeServisi;

    public OdemeForm(OdemeServisi odemeServisi, PoliceServisi policeServisi, bool silmeYetkisiVar)
    {
        InitializeComponent();
        _odemeServisi = odemeServisi;
        _policeServisi = policeServisi;

        btnSil.Enabled = silmeYetkisiVar;
        PoliceleriYukle();
        TaksitleriListele();
    }

    private void PoliceleriYukle()
    {
        try
        {
            lkpPolice.Properties.DataSource = PoliceSecenegi.Listele(_policeServisi);
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }

    private int? SeciliPoliceId => lkpPolice.EditValue is int id ? id : null;

    /// <summary>Seçili poliçenin taksitlerini tabloya, toplamları alttaki satıra yazar.</summary>
    private void TaksitleriListele(int? secilecekId = null)
    {
        try
        {
            List<Odeme> taksitler = SeciliPoliceId is int policeId
                ? _odemeServisi.PoliceninOdemeleri(policeId)
                : new List<Odeme>();

            gridTaksitler.DataSource = taksitler;

            if (secilecekId is int id)
            {
                int satir = gridViewTaksitler.LocateByValue(nameof(Odeme.Id), id);
                if (satir >= 0) gridViewTaksitler.FocusedRowHandle = satir;
            }

            // LINQ ile toplamlar
            decimal toplam = taksitler.Sum(t => t.Tutar);
            decimal odenen = taksitler.Where(t => t.OdendiMi).Sum(t => t.Tutar);
            int geciken = taksitler.Count(t => t.GecikmisMi);
            lblOzet.Text = SeciliPoliceId is null
                ? "Taksitleri görmek için bir poliçe seçin."
                : $"Toplam: {toplam:n2} TL    Ödenen: {odenen:n2} TL    Kalan: {toplam - odenen:n2} TL    Geciken taksit: {geciken}";
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }

    private Odeme? SeciliTaksit => gridViewTaksitler.GetFocusedRow() as Odeme;

    private void lkpPolice_EditValueChanged(object sender, EventArgs e) => TaksitleriListele();

    private void btnPlanOlustur_Click(object sender, EventArgs e)
    {
        if (SeciliPoliceId is not int policeId)
        {
            Mesaj.Bilgi("Lütfen önce bir poliçe seçin.");
            return;
        }

        try
        {
            var taksitler = _odemeServisi.TaksitPlaniOlustur(policeId, (int)spnTaksitSayisi.Value);
            TaksitleriListele();
            Mesaj.Bilgi($"{taksitler.Count} taksitlik ödeme planı oluşturuldu.");
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }

    private void btnOde_Click(object sender, EventArgs e)
    {
        Odeme? taksit = SeciliTaksit;
        if (taksit is null)
        {
            Mesaj.Bilgi("Lütfen ödenecek taksiti seçin.");
            return;
        }

        if (!Mesaj.Onay($"{taksit.TaksitNo}. taksit ({taksit.Tutar:n2} TL) ödendi olarak işaretlenecek. Emin misiniz?"))
            return;

        try
        {
            _odemeServisi.OdemeYap(taksit.Id);   // zaten ödenmişse IsKuraliException fırlar
            TaksitleriListele(taksit.Id);
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }

    private void btnSil_Click(object sender, EventArgs e)
    {
        Odeme? taksit = SeciliTaksit;
        if (taksit is null)
        {
            Mesaj.Bilgi("Lütfen silinecek taksiti seçin.");
            return;
        }

        if (!Mesaj.Onay($"{taksit.TaksitNo}. taksit silinecek. Emin misiniz?"))
            return;

        try
        {
            _odemeServisi.Sil(taksit.Id);   // ödenmiş taksit silinemez
            TaksitleriListele();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }

    private void btnYenile_Click(object sender, EventArgs e)
    {
        PoliceleriYukle();   // başka sekmede eklenen poliçeler de listeye gelsin
        TaksitleriListele(SeciliTaksit?.Id);
    }

    /// <summary>Satır renkleri: gecikmiş taksit kırmızı, ödenmiş taksit yeşil.</summary>
    private void gridViewTaksitler_RowStyle(object sender, RowStyleEventArgs e)
    {
        if (gridViewTaksitler.GetRow(e.RowHandle) is not Odeme taksit) return;

        if (taksit.GecikmisMi)
        {
            e.Appearance.ForeColor = Color.Firebrick;
            e.Appearance.FontStyleDelta = FontStyle.Bold;
        }
        else if (taksit.OdendiMi)
        {
            e.Appearance.ForeColor = Color.SeaGreen;
        }
    }

    /// <summary>Listeyi Excel dosyasına aktarır (veri SQL Server'da kalır).</summary>
    private void btnExcel_Click(object sender, EventArgs e) => ExcelAktarici.Aktar(gridTaksitler, "Taksitler");
}
