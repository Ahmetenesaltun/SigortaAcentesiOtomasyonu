using DevExpress.XtraEditors;
using SigortaPro.Business.Servisler;
using SigortaPro.Entities;
using SigortaPro.Entities.Enums;
using SigortaPro.UI.Yardimcilar;

namespace SigortaPro.UI.Formlar;

/// <summary>
/// Poliçe listesi. Dört farklı poliçe türü (Kasko, Trafik, Konut, Sağlık) aynı tabloda listelenir.
/// </summary>
public partial class PoliceListeForm : XtraForm
{
    /// <summary>
    /// Tablodaki bir satır. Farklı türdeki poliçeleri ortak sütunlarda göstermek için kullanılır.
    /// </summary>
    public sealed record PoliceSatiri(
        int Id, string PoliceNo, string Tur, string Musteri, string Detay,
        DateTime BaslangicTarihi, DateTime BitisTarihi, decimal Prim, PoliceDurumu Durum, Police Police);

    private readonly PoliceServisi _policeServisi;
    private readonly MusteriServisi _musteriServisi;
    private readonly AracServisi _aracServisi;

    public PoliceListeForm(PoliceServisi policeServisi, MusteriServisi musteriServisi,
                           AracServisi aracServisi, bool silmeYetkisiVar)
    {
        InitializeComponent();
        _policeServisi = policeServisi;
        _musteriServisi = musteriServisi;
        _aracServisi = aracServisi;

        btnSil.Enabled = silmeYetkisiVar;
        EnumMetinleri.PoliceDurumlariniDoldur(repoDurum);

        // Başka sekmeden dönünce liste güncellenir (ör. bir poliçe yenilendiyse).
        Activated += (_, _) => Listele(SeciliPolice?.Id);
        Listele();
    }

    private void Listele(int? secilecekId = null)
    {
        try
        {
            gridPoliceler.DataSource = _policeServisi.Listele()
                .OrderByDescending(p => p.BaslangicTarihi)
                .Select(p => new PoliceSatiri(
                    p.Id, p.PoliceNo,
                    p.PoliceTuru,                 // her alt sınıf kendi adını verir (override)
                    p.Musteri?.AdSoyad ?? "",
                    DetayMetni(p),
                    p.BaslangicTarihi, p.BitisTarihi, p.Prim, p.Durum, p))
                .ToList();

            if (secilecekId is int id)
            {
                int satir = gridViewPoliceler.LocateByValue(nameof(PoliceSatiri.Id), id);
                if (satir >= 0) gridViewPoliceler.FocusedRowHandle = satir;
            }
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }

    /// <summary>Poliçenin türüne göre kısa bilgi: "is" ile nesnenin gerçek türüne bakılır.</summary>
    internal static string DetayMetni(Police police) => police switch
    {
        AracPolicesi a => $"{a.Arac?.Plaka} - {a.Arac?.Marka} {a.Arac?.Model}, hasarsızlık {a.HasarsizlikKademesi}. kademe",
        KonutPolicesi k => $"{k.Metrekare} m², {k.BinaYasi} yaşında bina, {k.DepremBolgesi}. deprem bölgesi",
        SaglikPolicesi s => $"{s.SigortaliYasi} yaş, kronik hastalık {(s.KronikHastalikVarMi ? "var" : "yok")}",
        _ => ""
    };

    private Police? SeciliPolice => (gridViewPoliceler.GetFocusedRow() as PoliceSatiri)?.Police;

    private void btnYeni_Click(object sender, EventArgs e)
    {
        using var form = new PoliceDuzenleForm(_policeServisi, _musteriServisi, _aracServisi, null);
        if (form.ShowDialog(this) == DialogResult.OK)
            Listele(form.KaydedilenPolice?.Id);
    }

    private void btnDuzenle_Click(object sender, EventArgs e) => SeciliyiDuzenle();

    private void gridViewPoliceler_DoubleClick(object sender, EventArgs e) => SeciliyiDuzenle();

    private void SeciliyiDuzenle()
    {
        Police? police = SeciliPolice;
        if (police is null)
        {
            Mesaj.Bilgi("Lütfen düzenlemek için bir poliçe seçin.");
            return;
        }

        using var form = new PoliceDuzenleForm(_policeServisi, _musteriServisi, _aracServisi, police);
        form.ShowDialog(this);
        Listele(police.Id);
    }

    private void btnSil_Click(object sender, EventArgs e)
    {
        Police? police = SeciliPolice;
        if (police is null)
        {
            Mesaj.Bilgi("Lütfen silmek için bir poliçe seçin.");
            return;
        }

        if (!Mesaj.Onay($"{police.PoliceNo} numaralı poliçe ve ona bağlı ödenmemiş taksitler silinecek. Emin misiniz?"))
            return;

        try
        {
            _policeServisi.Sil(police.Id);
            Listele();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }

    private void btnYenile_Click(object sender, EventArgs e) => Listele(SeciliPolice?.Id);

    /// <summary>Listeyi Excel dosyasına aktarır (veri SQL Server'da kalır).</summary>
    private void btnExcel_Click(object sender, EventArgs e) => ExcelAktarici.Aktar(gridPoliceler, "Policeler");
}
