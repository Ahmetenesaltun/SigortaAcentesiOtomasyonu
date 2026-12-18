using DevExpress.XtraEditors;
using SigortaPro.Business.Servisler;
using SigortaPro.Entities;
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

        Listele();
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

    private void gridViewHasarlar_DoubleClick(object sender, EventArgs e) => SeciliyiDuzenle();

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

    private void btnYenile_Click(object sender, EventArgs e) => Listele(SeciliHasar?.Id);
}
