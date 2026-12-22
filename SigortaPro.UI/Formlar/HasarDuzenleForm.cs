using DevExpress.XtraEditors;
using SigortaPro.Business.Servisler;
using SigortaPro.Entities;
using SigortaPro.Entities.Enums;
using SigortaPro.UI.Yardimcilar;

namespace SigortaPro.UI.Formlar;

/// <summary>Yeni hasar dosyası açma ve mevcut dosyayı düzenleme formu (LayoutControl).</summary>
public partial class HasarDuzenleForm : XtraForm
{
    private readonly HasarServisi _hasarServisi;
    private readonly HasarDosyasi? _duzenlenenHasar;   // null ise yeni kayıt

    public HasarDosyasi? KaydedilenHasar { get; private set; }

    public HasarDuzenleForm(HasarServisi hasarServisi, PoliceServisi policeServisi, HasarDosyasi? hasar)
    {
        InitializeComponent();
        IconOptions.Icon = Simge.Uygulama; // başlık çubuğundaki simge
        _hasarServisi = hasarServisi;
        _duzenlenenHasar = hasar;

        lkpPolice.Properties.DataSource = PoliceSecenegi.Listele(policeServisi);
        EnumMetinleri.HasarDurumlariniDoldur(cmbDurum.Properties);

        if (hasar is null)
        {
            Text = "Yeni Hasar Dosyası";
            dtTarih.DateTime = DateTime.Today;
            cmbDurum.EditValue = HasarDurumu.Acik;
        }
        else
        {
            Text = $"Hasar Dosyası Düzenle - {hasar.Police?.PoliceNo}";
            lkpPolice.EditValue = hasar.PoliceId;
            lkpPolice.Enabled = false;   // dosya başka poliçeye taşınamaz
            dtTarih.DateTime = hasar.Tarih;
            memoAciklama.Text = hasar.Aciklama;
            spnTutar.Value = hasar.TahminiTutar;
            cmbDurum.EditValue = hasar.Durum;
        }
        KarakterSayisiniGoster();
    }

    /// <summary>Açıklama en az 20 karakter olmalı; kullanıcı kaç karakter yazdığını görsün.</summary>
    private void KarakterSayisiniGoster() =>
        lciAciklama.Text = $"Açıklama ({memoAciklama.Text.Trim().Length} karakter)";

    private void memoAciklama_EditValueChanged(object sender, EventArgs e) => KarakterSayisiniGoster();

    private void btnKaydet_Click(object sender, EventArgs e)
    {
        HasarDosyasi hasar = _duzenlenenHasar ?? new HasarDosyasi();

        hasar.PoliceId = lkpPolice.EditValue is int policeId ? policeId : 0;
        hasar.Tarih = dtTarih.DateTime.Date;
        hasar.Aciklama = memoAciklama.Text.Trim();
        hasar.TahminiTutar = spnTutar.Value;
        hasar.Durum = cmbDurum.EditValue is HasarDurumu durum ? durum : HasarDurumu.Acik;

        try
        {
            // Poliçe aktif mi, tarih poliçe süresi içinde mi, açıklama yeterli mi: iş katmanında.
            if (_duzenlenenHasar is null)
                _hasarServisi.Ekle(hasar);
            else
                _hasarServisi.Guncelle(hasar);

            KaydedilenHasar = hasar;
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }

    private void btnIptal_Click(object sender, EventArgs e) => DialogResult = DialogResult.Cancel;
}
