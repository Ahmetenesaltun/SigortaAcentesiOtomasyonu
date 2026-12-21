using DevExpress.XtraEditors;
using SigortaPro.Business.Servisler;
using SigortaPro.Entities;
using SigortaPro.UI.Yardimcilar;

namespace SigortaPro.UI.Formlar;

/// <summary>
/// Müşteri listesi: GridControl'de listeleme, arama, ekleme, düzenleme, silme.
/// Ana formun içinde sekme olarak açılır.
/// </summary>
public partial class MusteriListeForm : XtraForm
{
    private readonly MusteriServisi _musteriServisi;

    public MusteriListeForm(MusteriServisi musteriServisi, bool silmeYetkisiVar)
    {
        InitializeComponent();
        _musteriServisi = musteriServisi;

        // Rol kuralı ekranda da gösterilir: personel için Sil butonu pasif.
        btnSil.Enabled = silmeYetkisiVar;

        Listele();
    }

    /// <summary>Müşterileri veritabanından çekip tabloya bağlar.</summary>
    private void Listele(int? secilecekId = null)
    {
        try
        {
            gridMusteriler.DataSource = _musteriServisi.Listele()
                .OrderBy(m => m.Ad).ThenBy(m => m.Soyad).ToList();

            // Ekleme/düzenlemeden sonra o satırı tekrar seçili yap.
            if (secilecekId is int id)
            {
                int satir = gridViewMusteriler.LocateByValue(nameof(Musteri.Id), id);
                if (satir >= 0) gridViewMusteriler.FocusedRowHandle = satir;
            }
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }

    /// <summary>Tablodaki seçili satırın Musteri nesnesi (seçim yoksa null).</summary>
    private Musteri? SeciliMusteri => gridViewMusteriler.GetFocusedRow() as Musteri;

    private void btnYeni_Click(object sender, EventArgs e)
    {
        using var form = new MusteriDuzenleForm(_musteriServisi, null);
        if (form.ShowDialog(this) == DialogResult.OK)
            Listele(form.KaydedilenMusteri?.Id);
    }

    private void btnDuzenle_Click(object sender, EventArgs e) => SeciliyiDuzenle();

    // Satıra çift tıklayınca da düzenleme açılır.
    private void gridViewMusteriler_DoubleClick(object sender, EventArgs e) => SeciliyiDuzenle();

    private void SeciliyiDuzenle()
    {
        Musteri? musteri = SeciliMusteri;
        if (musteri is null)
        {
            Mesaj.Bilgi("Lütfen düzenlemek için bir müşteri seçin.");
            return;
        }

        using var form = new MusteriDuzenleForm(_musteriServisi, musteri);
        form.ShowDialog(this);
        Listele(musteri.Id);
    }

    private void btnSil_Click(object sender, EventArgs e)
    {
        Musteri? musteri = SeciliMusteri;
        if (musteri is null)
        {
            Mesaj.Bilgi("Lütfen silmek için bir müşteri seçin.");
            return;
        }

        if (!Mesaj.Onay($"{musteri.AdSoyad} adlı müşteri ve ona bağlı araçlar silinecek. Emin misiniz?"))
            return;

        try
        {
            _musteriServisi.Sil(musteri.Id);
            Listele();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }

    private void btnYenile_Click(object sender, EventArgs e) => Listele(SeciliMusteri?.Id);

    /// <summary>Listeyi Excel dosyasına aktarır (veri SQL Server'da kalır).</summary>
    private void btnExcel_Click(object sender, EventArgs e) => ExcelAktarici.Aktar(gridMusteriler, "Musteriler");
}
