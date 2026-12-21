using DevExpress.XtraEditors;
using SigortaPro.Business.Servisler;
using SigortaPro.Entities;
using SigortaPro.UI.Yardimcilar;

namespace SigortaPro.UI.Formlar;

/// <summary>
/// Araç listesi: GridControl'de listeleme, arama, ekleme, düzenleme, silme.
/// Her aracın sahibi olan müşteri de listede görünür (Include ile birlikte getirilir).
/// </summary>
public partial class AracListeForm : XtraForm
{
    private readonly AracServisi _aracServisi;
    private readonly MusteriServisi _musteriServisi;

    public AracListeForm(AracServisi aracServisi, MusteriServisi musteriServisi, bool silmeYetkisiVar)
    {
        InitializeComponent();
        _aracServisi = aracServisi;
        _musteriServisi = musteriServisi;

        btnSil.Enabled = silmeYetkisiVar;              // personel silemez
        EnumMetinleri.AracTipleriniDoldur(repoAracTipi); // "Otobus" yerine "Otobüs" görünsün

        Listele();
    }

    private void Listele(int? secilecekId = null)
    {
        try
        {
            gridAraclar.DataSource = _aracServisi.Listele().OrderBy(a => a.Plaka).ToList();

            if (secilecekId is int id)
            {
                int satir = gridViewAraclar.LocateByValue(nameof(Arac.Id), id);
                if (satir >= 0) gridViewAraclar.FocusedRowHandle = satir;
            }
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }

    private Arac? SeciliArac => gridViewAraclar.GetFocusedRow() as Arac;

    private void btnYeni_Click(object sender, EventArgs e)
    {
        using var form = new AracDuzenleForm(_aracServisi, _musteriServisi, null);
        if (form.ShowDialog(this) == DialogResult.OK)
            Listele(form.KaydedilenArac?.Id);
    }

    private void btnDuzenle_Click(object sender, EventArgs e) => SeciliyiDuzenle();

    private void gridViewAraclar_DoubleClick(object sender, EventArgs e) => SeciliyiDuzenle();

    private void SeciliyiDuzenle()
    {
        Arac? arac = SeciliArac;
        if (arac is null)
        {
            Mesaj.Bilgi("Lütfen düzenlemek için bir araç seçin.");
            return;
        }

        using var form = new AracDuzenleForm(_aracServisi, _musteriServisi, arac);
        form.ShowDialog(this);
        Listele(arac.Id);
    }

    private void btnSil_Click(object sender, EventArgs e)
    {
        Arac? arac = SeciliArac;
        if (arac is null)
        {
            Mesaj.Bilgi("Lütfen silmek için bir araç seçin.");
            return;
        }

        if (!Mesaj.Onay($"{arac.Plaka} plakalı araç silinecek. Emin misiniz?"))
            return;

        try
        {
            _aracServisi.Sil(arac.Id);
            Listele();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }

    private void btnYenile_Click(object sender, EventArgs e) => Listele(SeciliArac?.Id);

    /// <summary>Listeyi Excel dosyasına aktarır (veri SQL Server'da kalır).</summary>
    private void btnExcel_Click(object sender, EventArgs e) => ExcelAktarici.Aktar(gridAraclar, "Araclar");
}
