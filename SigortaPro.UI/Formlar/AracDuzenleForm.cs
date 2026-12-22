using DevExpress.XtraEditors;
using SigortaPro.Business.Servisler;
using SigortaPro.Entities;
using SigortaPro.Entities.Enums;
using SigortaPro.UI.Yardimcilar;

namespace SigortaPro.UI.Formlar;

/// <summary>Yeni araç ekleme ve mevcut aracı düzenleme formu (LayoutControl).</summary>
public partial class AracDuzenleForm : XtraForm
{
    private readonly AracServisi _aracServisi;
    private readonly Arac? _duzenlenenArac;   // null ise yeni kayıt

    public Arac? KaydedilenArac { get; private set; }

    public AracDuzenleForm(AracServisi aracServisi, MusteriServisi musteriServisi, Arac? arac)
    {
        InitializeComponent();
        IconOptions.Icon = Simge.Uygulama; // başlık çubuğundaki simge
        _aracServisi = aracServisi;
        _duzenlenenArac = arac;

        // Müşteri açılır listesi: ekranda ad soyad görünür, arka planda Id tutulur.
        lkpMusteri.Properties.DataSource = musteriServisi.Listele()
            .OrderBy(m => m.Ad).ThenBy(m => m.Soyad).ToList();
        EnumMetinleri.AracTipleriniDoldur(cmbAracTipi.Properties);

        if (arac is null)
        {
            Text = "Yeni Araç";
            spnYil.Value = DateTime.Today.Year;
            cmbAracTipi.EditValue = AracTipi.Otomobil;
        }
        else
        {
            Text = $"Araç Düzenle - {arac.Plaka}";
            lkpMusteri.EditValue = arac.MusteriId;
            txtPlaka.Text = arac.Plaka;
            txtMarka.Text = arac.Marka;
            txtModel.Text = arac.Model;
            spnYil.Value = arac.Yil;
            cmbAracTipi.EditValue = arac.AracTipi;
            spnDeger.Value = arac.Deger;
        }
    }

    private void btnKaydet_Click(object sender, EventArgs e)
    {
        Arac arac = _duzenlenenArac ?? new Arac();

        arac.MusteriId = lkpMusteri.EditValue is int musteriId ? musteriId : 0;
        arac.Plaka = txtPlaka.Text;
        arac.Marka = txtMarka.Text.Trim();
        arac.Model = txtModel.Text.Trim();
        arac.Yil = (int)spnYil.Value;
        arac.AracTipi = cmbAracTipi.EditValue is AracTipi tip ? tip : AracTipi.Otomobil;
        arac.Deger = spnDeger.Value;

        try
        {
            // Plaka biçimi, plaka tekrarı, yıl ve değer kontrolleri iş katmanında.
            if (_duzenlenenArac is null)
                _aracServisi.Ekle(arac);
            else
                _aracServisi.Guncelle(arac);

            KaydedilenArac = arac;
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }

    private void btnIptal_Click(object sender, EventArgs e) => DialogResult = DialogResult.Cancel;
}
