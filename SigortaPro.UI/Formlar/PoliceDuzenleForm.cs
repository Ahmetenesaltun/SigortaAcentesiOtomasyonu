using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using DevExpress.XtraLayout.Utils;
using SigortaPro.Business.Exceptions;
using SigortaPro.Business.Servisler;
using SigortaPro.Entities;
using SigortaPro.Entities.Enums;
using SigortaPro.UI.Yardimcilar;

namespace SigortaPro.UI.Formlar;

/// <summary>
/// Poliçe ekleme/düzenleme formu.
/// Seçilen türe göre ilgili alanlar görünür; her değişiklikte prim otomatik yeniden hesaplanır.
/// </summary>
public partial class PoliceDuzenleForm : XtraForm
{
    private const string Kasko = "Kasko", Trafik = "Trafik", Konut = "Konut", Saglik = "Sağlık";

    private readonly PoliceServisi _policeServisi;
    private readonly AracServisi _aracServisi;
    private readonly Police? _duzenlenenPolice;   // null ise yeni kayıt
    private bool _yukleniyor = true;              // form doldurulurken prim hesaplanmasın

    public Police? KaydedilenPolice { get; private set; }

    public PoliceDuzenleForm(PoliceServisi policeServisi, MusteriServisi musteriServisi,
                             AracServisi aracServisi, Police? police)
    {
        InitializeComponent();
        IconOptions.Icon = Simge.Uygulama; // başlık çubuğundaki simge
        _policeServisi = policeServisi;
        _aracServisi = aracServisi;
        _duzenlenenPolice = police;

        foreach (string tur in new[] { Kasko, Trafik, Konut, Saglik })
            cmbTur.Properties.Items.Add(new DevExpress.XtraEditors.Controls.ImageComboBoxItem(tur, tur));
        EnumMetinleri.PoliceDurumlariniDoldur(cmbDurum.Properties);
        lkpMusteri.Properties.DataSource = musteriServisi.Listele()
            .OrderBy(m => m.Ad).ThenBy(m => m.Soyad).ToList();

        if (police is null)
        {
            Text = "Yeni Poliçe";
            cmbTur.EditValue = Kasko;
            dtBaslangic.DateTime = DateTime.Today;
            dtBitis.DateTime = DateTime.Today.AddYears(1);
            cmbDurum.EditValue = PoliceDurumu.Aktif;
        }
        else
        {
            Text = $"Poliçe Düzenle - {police.PoliceNo}";
            FormuDoldur(police);
            cmbTur.Enabled = false;   // kayıtlı poliçenin türü değiştirilemez
        }

        _yukleniyor = false;
        AlanlariGoster();
        PrimiGoster();
    }

    private string SeciliTur => cmbTur.EditValue as string ?? Kasko;

    /// <summary>Seçilen türe göre doğru alt sınıftan nesne oluşturur.</summary>
    private static Police YeniPolice(string tur) => tur switch
    {
        Kasko => new KaskoPolicesi(),
        Trafik => new TrafikPolicesi(),
        Konut => new KonutPolicesi(),
        _ => new SaglikPolicesi()
    };

    /// <summary>Kayıtlı poliçenin bilgilerini kutulara yazar (düzenleme modu).</summary>
    private void FormuDoldur(Police police)
    {
        cmbTur.EditValue = police.PoliceTuru;
        lkpMusteri.EditValue = police.MusteriId;
        AraclariYukle();
        dtBaslangic.DateTime = police.BaslangicTarihi;
        dtBitis.DateTime = police.BitisTarihi;
        cmbDurum.EditValue = police.Durum;

        switch (police)
        {
            case AracPolicesi a:
                lkpArac.EditValue = a.AracId;
                spnKademe.Value = a.HasarsizlikKademesi;
                break;
            case KonutPolicesi k:
                spnMetrekare.Value = k.Metrekare;
                spnBinaYasi.Value = k.BinaYasi;
                spnDeprem.Value = k.DepremBolgesi;
                break;
            case SaglikPolicesi s:
                spnYas.Value = s.SigortaliYasi;
                chkKronik.Checked = s.KronikHastalikVarMi;
                break;
        }
    }

    /// <summary>Kutulardaki bilgileri poliçe nesnesine yazar. Türe özel alanlar "switch" ile seçilir.</summary>
    private void NesneyiDoldur(Police police)
    {
        police.MusteriId = lkpMusteri.EditValue is int musteriId ? musteriId : 0;
        police.BaslangicTarihi = dtBaslangic.DateTime.Date;
        police.BitisTarihi = dtBitis.DateTime.Date;
        police.Durum = cmbDurum.EditValue is PoliceDurumu durum ? durum : PoliceDurumu.Aktif;

        switch (police)
        {
            case AracPolicesi a:
                a.AracId = lkpArac.EditValue is int aracId ? aracId : 0;
                a.HasarsizlikKademesi = (int)spnKademe.Value;
                break;
            case KonutPolicesi k:
                k.Metrekare = (int)spnMetrekare.Value;
                k.BinaYasi = (int)spnBinaYasi.Value;
                k.DepremBolgesi = (int)spnDeprem.Value;
                break;
            case SaglikPolicesi s:
                s.SigortaliYasi = (int)spnYas.Value;
                s.KronikHastalikVarMi = chkKronik.Checked;
                break;
        }
    }

    /// <summary>Sadece seçilen türe ait alanları gösterir.</summary>
    private void AlanlariGoster()
    {
        string tur = SeciliTur;
        Goster(tur is Kasko or Trafik, lciArac, lciKademe);
        Goster(tur == Konut, lciMetrekare, lciBinaYasi, lciDeprem);
        Goster(tur == Saglik, lciYas, lciKronik);
    }

    private static void Goster(bool gorunsun, params LayoutControlItem[] ogeler)
    {
        foreach (var oge in ogeler)
            oge.Visibility = gorunsun ? LayoutVisibility.Always : LayoutVisibility.Never;
    }

    /// <summary>Araç listesinde sadece seçilen müşterinin araçları görünür.</summary>
    private void AraclariYukle()
    {
        int musteriId = lkpMusteri.EditValue is int id ? id : 0;
        var araclar = musteriId > 0 ? _aracServisi.MusterininAraclari(musteriId) : new List<Arac>();
        lkpArac.Properties.DataSource = araclar;

        if (lkpArac.EditValue is int aracId && araclar.All(a => a.Id != aracId))
            lkpArac.EditValue = null;   // önceki müşterinin aracı seçili kalmasın
    }

    /// <summary>
    /// Otomatik prim hesabı: kutulardan geçici bir poliçe nesnesi oluşturulur ve
    /// iş katmanına hesaplatılır. Hangi formülün çalışacağına nesnenin türü karar verir
    /// (KaskoPolicesi, KonutPolicesi... kendi PrimHesapla() metodunu çalıştırır).
    /// </summary>
    private void PrimiGoster()
    {
        if (_yukleniyor) return;

        Police gecici = YeniPolice(SeciliTur);
        if (_duzenlenenPolice is not null)
        {
            gecici.Id = _duzenlenenPolice.Id;
            gecici.PoliceNo = _duzenlenenPolice.PoliceNo;
        }
        NesneyiDoldur(gecici);

        try
        {
            decimal prim = _policeServisi.PrimHesapla(gecici);
            lblPrim.Text = $"Hesaplanan Prim: {prim:n2} TL";
        }
        catch (DogrulamaException ex)
        {
            lblPrim.Text = "Prim hesaplanamadı: " + ex.Hatalar[0];
        }
        catch (Exception ex)
        {
            lblPrim.Text = "Prim hesaplanamadı: " + ex.Message;
        }
    }

    private void cmbTur_EditValueChanged(object sender, EventArgs e)
    {
        if (_yukleniyor) return;
        AlanlariGoster();
        PrimiGoster();
    }

    private void lkpMusteri_EditValueChanged(object sender, EventArgs e)
    {
        if (_yukleniyor) return;
        AraclariYukle();
        PrimiGoster();
    }

    // Diğer tüm kutular değişince prim yeniden hesaplanır.
    private void Alan_EditValueChanged(object sender, EventArgs e) => PrimiGoster();

    private void btnKaydet_Click(object sender, EventArgs e)
    {
        Police police = _duzenlenenPolice ?? YeniPolice(SeciliTur);
        NesneyiDoldur(police);

        try
        {
            // Poliçe no ve prim iş katmanında otomatik belirlenir.
            if (_duzenlenenPolice is null)
            {
                _policeServisi.Ekle(police);
                Mesaj.Bilgi($"{police.PoliceNo} numaralı poliçe kaydedildi.{Environment.NewLine}" +
                            $"Prim: {police.Prim:n2} TL");
            }
            else
            {
                _policeServisi.Guncelle(police);
            }

            KaydedilenPolice = police;
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }

    private void btnIptal_Click(object sender, EventArgs e) => DialogResult = DialogResult.Cancel;
}
