using DevExpress.XtraEditors;
using SigortaPro.Business.Servisler;
using SigortaPro.Entities;
using SigortaPro.UI.Yardimcilar;

namespace SigortaPro.UI.Formlar;

/// <summary>Kullanıcı adı ve şifre ile giriş ekranı.</summary>
public partial class GirisForm : XtraForm
{
    private readonly PersonelServisi _personelServisi;

    /// <summary>Giriş başarılı olursa giriş yapan personel burada tutulur.</summary>
    public Personel? GirisYapanPersonel { get; private set; }

    public GirisForm(PersonelServisi personelServisi)
    {
        InitializeComponent();
        IconOptions.Icon = Simge.Uygulama; // başlık çubuğundaki simge
        _personelServisi = personelServisi;
    }

    private void btnGiris_Click(object sender, EventArgs e)
    {
        try
        {
            // Kontrol iş katmanında: boş alan -> DogrulamaException, hatalı şifre -> IsKuraliException
            GirisYapanPersonel = _personelServisi.GirisYap(txtKullaniciAdi.Text, txtSifre.Text);
            DialogResult = DialogResult.OK;   // Form kapanır, Program.cs ana formu açar
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
            txtSifre.Text = string.Empty;
            txtSifre.Focus();
        }
    }

    private void btnIptal_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
    }
}
