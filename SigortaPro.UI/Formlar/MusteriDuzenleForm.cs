using DevExpress.XtraEditors;
using SigortaPro.Business.Servisler;
using SigortaPro.Entities;
using SigortaPro.UI.Yardimcilar;

namespace SigortaPro.UI.Formlar;

/// <summary>
/// Yeni müşteri ekleme ve mevcut müşteriyi düzenleme formu (ikisi için tek form).
/// Alanlar DevExpress LayoutControl ile düzenlenmiştir.
/// </summary>
public partial class MusteriDuzenleForm : XtraForm
{
    private readonly MusteriServisi _musteriServisi;
    private readonly Musteri? _duzenlenenMusteri;   // null ise yeni kayıt

    /// <summary>Kayıt başarılı olursa kaydedilen müşteri (listede seçmek için).</summary>
    public Musteri? KaydedilenMusteri { get; private set; }

    public MusteriDuzenleForm(MusteriServisi musteriServisi, Musteri? musteri)
    {
        InitializeComponent();
        IconOptions.Icon = Simge.Uygulama; // başlık çubuğundaki simge
        _musteriServisi = musteriServisi;
        _duzenlenenMusteri = musteri;

        if (musteri is null)
        {
            Text = "Yeni Müşteri";
        }
        else
        {
            Text = $"Müşteri Düzenle - {musteri.AdSoyad}";
            // Mevcut bilgileri kutulara doldur
            txtAd.Text = musteri.Ad;
            txtSoyad.Text = musteri.Soyad;
            txtTcKimlikNo.Text = musteri.TcKimlikNo;
            txtTelefon.Text = musteri.Telefon;
            txtEposta.Text = musteri.Eposta;
            memoAdres.Text = musteri.Adres;
        }
    }

    private void btnKaydet_Click(object sender, EventArgs e)
    {
        // Yeni kayıtsa boş bir nesne oluştur, düzenlemeyse mevcut nesneyi kullan.
        Musteri musteri = _duzenlenenMusteri ?? new Musteri();

        musteri.Ad = txtAd.Text;
        musteri.Soyad = txtSoyad.Text;
        musteri.TcKimlikNo = txtTcKimlikNo.Text.Trim();
        musteri.Telefon = txtTelefon.Text.Trim();
        musteri.Eposta = BosIseNull(txtEposta.Text);
        musteri.Adres = BosIseNull(memoAdres.Text);

        try
        {
            // Doğrulama iş katmanında yapılır; hata varsa DogrulamaException fırlar.
            if (_duzenlenenMusteri is null)
                _musteriServisi.Ekle(musteri);
            else
                _musteriServisi.Guncelle(musteri);

            KaydedilenMusteri = musteri;
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);   // Form açık kalır, kullanıcı düzeltip tekrar dener.
        }
    }

    private void btnIptal_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
    }

    private static string? BosIseNull(string? metin) =>
        string.IsNullOrWhiteSpace(metin) ? null : metin.Trim();
}
