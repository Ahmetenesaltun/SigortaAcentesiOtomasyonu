using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using SigortaPro.Business.Servisler;
using SigortaPro.Entities;
using SigortaPro.UI.Yardimcilar;

namespace SigortaPro.UI.Formlar;

/// <summary>
/// Süresi dolan veya 30 gün içinde dolacak poliçeleri listeler ve seçileni tek tıkla bir yıl yeniler.
/// Hangi poliçenin yenilenebileceğine ekran değil iş katmanı (PoliceServisi) karar verir.
/// </summary>
public class PoliceYenilemeForm : XtraForm
{
    /// <summary>Tablodaki bir satır.</summary>
    public sealed record YenilemeSatiri(
        int Id, string PoliceNo, string Tur, string Musteri, string Detay,
        DateTime BitisTarihi, int KalanGun, decimal Prim);

    private readonly PoliceServisi _policeServisi;
    private readonly GridControl _grid = new() { Dock = DockStyle.Fill };
    private readonly GridView _view = new();
    private readonly SimpleButton _btnPoliceyiYenile = new()
    {
        Text = "Poliçeyi Yenile (1 Yıl)", Location = new Point(10, 8), Size = new Size(170, 30)
    };
    private readonly LabelControl _lblBilgi = new() { Location = new Point(194, 16) };

    public PoliceYenilemeForm(PoliceServisi policeServisi)
    {
        _policeServisi = policeServisi;
        Text = "Poliçe Yenileme";
        ClientSize = new Size(900, 500);

        EkraniKur();

        // Sekmeye her dönüşte liste güncellenir (ör. poliçe ekranında yeni poliçe eklendiyse).
        Activated += (_, _) => Listele();
        Listele();
    }

    private void EkraniKur()
    {
        var panel = new PanelControl
        {
            Dock = DockStyle.Top, Height = 46,
            BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        };
        panel.Controls.Add(_btnPoliceyiYenile);
        panel.Controls.Add(_lblBilgi);
        _btnPoliceyiYenile.Click += (_, _) => SeciliyiYenile();

        _grid.MainView = _view;
        _grid.ViewCollection.Add(_view);
        _view.OptionsBehavior.Editable = false;
        _view.OptionsDetail.EnableMasterViewMode = false;
        _view.OptionsView.ShowGroupPanel = false;
        _view.OptionsFind.AlwaysVisible = true;
        _view.OptionsFind.FindNullPrompt = "Poliçe no, müşteri, plaka veya tür ile ara...";

        SutunEkle(nameof(YenilemeSatiri.PoliceNo), "Poliçe No", 110);
        SutunEkle(nameof(YenilemeSatiri.Tur), "Tür", 80);
        SutunEkle(nameof(YenilemeSatiri.Musteri), "Müşteri", 130);
        SutunEkle(nameof(YenilemeSatiri.Detay), "Detay", 280);
        SutunEkle(nameof(YenilemeSatiri.BitisTarihi), "Bitiş", 90, "dd.MM.yyyy", DevExpress.Utils.FormatType.DateTime);
        SutunEkle(nameof(YenilemeSatiri.KalanGun), "Kalan Gün", 80);
        SutunEkle(nameof(YenilemeSatiri.Prim), "Eski Prim (TL)", 100, "n2", DevExpress.Utils.FormatType.Numeric);

        _view.RowStyle += (_, e) =>
        {
            // Süresi dolmuş poliçeler kırmızı görünür.
            if (_view.GetRow(e.RowHandle) is YenilemeSatiri { KalanGun: <= 0 })
                e.Appearance.ForeColor = Color.Firebrick;
        };
        _view.DoubleClick += (_, _) => SeciliyiYenile();

        Controls.Add(_grid);
        Controls.Add(panel);
    }

    private void SutunEkle(string alan, string baslik, int genislik, string? bicim = null,
                           DevExpress.Utils.FormatType bicimTuru = DevExpress.Utils.FormatType.None)
    {
        GridColumn sutun = _view.Columns.AddVisible(alan, baslik);
        sutun.Width = genislik;
        if (bicim is not null)
        {
            sutun.DisplayFormat.FormatType = bicimTuru;
            sutun.DisplayFormat.FormatString = bicim;
        }
    }

    private void Listele()
    {
        try
        {
            List<YenilemeSatiri> satirlar = _policeServisi.YenilenebilirPoliceler()
                .Select(p => new YenilemeSatiri(
                    p.Id, p.PoliceNo, p.PoliceTuru, p.Musteri?.AdSoyad ?? "", PoliceListeForm.DetayMetni(p),
                    p.BitisTarihi, (p.BitisTarihi.Date - DateTime.Today).Days, p.Prim))
                .ToList();

            _grid.DataSource = satirlar;
            _btnPoliceyiYenile.Enabled = satirlar.Count > 0;
            _lblBilgi.Text = satirlar.Count > 0
                ? $"Süresi dolan veya {PoliceServisi.YenilemeGunu} gün içinde dolacak {satirlar.Count} poliçe var."
                : $"Süresi dolan veya {PoliceServisi.YenilemeGunu} gün içinde dolacak poliçe yok.";
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }

    private void SeciliyiYenile()
    {
        if (_view.GetFocusedRow() is not YenilemeSatiri satir)
        {
            Mesaj.Bilgi("Lütfen yenilemek için bir poliçe seçin.");
            return;
        }

        if (!Mesaj.Onay($"{satir.Musteri} adına kayıtlı {satir.PoliceNo} numaralı {satir.Tur} poliçesi bir yıl yenilenecek. Emin misiniz?"))
            return;

        try
        {
            Police yeni = _policeServisi.Yenile(satir.Id);
            Mesaj.Bilgi($"Poliçe yenilendi.{Environment.NewLine}{Environment.NewLine}" +
                        $"Yeni poliçe no: {yeni.PoliceNo}{Environment.NewLine}" +
                        $"Dönem: {yeni.BaslangicTarihi:dd.MM.yyyy} - {yeni.BitisTarihi:dd.MM.yyyy}{Environment.NewLine}" +
                        $"Prim: {yeni.Prim:n2} TL (önceki dönem: {satir.Prim:n2} TL){Environment.NewLine}{Environment.NewLine}" +
                        "Taksit planını Ödemeler ekranından oluşturabilirsiniz.");
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
        Listele();
    }
}
