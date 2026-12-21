using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using SigortaPro.Business.Servisler;
using SigortaPro.UI.Yardimcilar;

namespace SigortaPro.UI.Formlar;

/// <summary>
/// Gösterge paneli (dashboard): giriş yapınca ilk açılan ekran.
/// Üstte özet kartlar, ortada iki DevExpress grafiği (ChartControl), altta yaklaşan/geciken taksitler.
/// Ekran tasarımcı yerine kodla kuruldu; veriler OzetServisi'nden gelir.
/// </summary>
public class DashboardForm : XtraForm
{
    private readonly OzetServisi _servis;

    private readonly LabelControl _lblMusteri = new();
    private readonly LabelControl _lblPolice = new();
    private readonly LabelControl _lblTahsilat = new();
    private readonly LabelControl _lblGeciken = new();
    private readonly LabelControl _lblHasar = new();
    private readonly LabelControl _lblGuncelleme = new();
    private readonly ChartControl _pasta = new();
    private readonly ChartControl _cubuk = new();
    private readonly GridControl _grid = new();
    private readonly GridView _gridView;

    public DashboardForm(OzetServisi servis)
    {
        _servis = servis;
        _gridView = new GridView(_grid);
        Text = "Gösterge Paneli";
        Size = new Size(1100, 700);

        EkraniKur();
        Yenile();
        // Başka sekmede kayıt eklenip bu sekmeye dönülünce rakamlar güncellensin.
        Activated += (_, _) => Yenile();
    }

    // ---------------- Ekran düzeni ----------------

    private void EkraniKur()
    {
        var duzen = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3, Padding = new Padding(10) };
        duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        duzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 120));
        duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
        duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 45));

        // 1. satır: 5 özet kart
        var kartlar = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 5, RowCount = 1, Margin = new Padding(0) };
        for (int i = 0; i < 5; i++)
            kartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
        kartlar.Controls.Add(Kart("Müşteri", _lblMusteri, Color.FromArgb(31, 78, 121)), 0, 0);
        kartlar.Controls.Add(Kart("Aktif Poliçe / Toplam Prim", _lblPolice, Color.FromArgb(46, 125, 50)), 1, 0);
        kartlar.Controls.Add(Kart("Tahsil Edilen", _lblTahsilat, Color.FromArgb(0, 121, 107)), 2, 0);
        kartlar.Controls.Add(Kart("Geciken Taksit", _lblGeciken, Color.FromArgb(198, 40, 40)), 3, 0);
        kartlar.Controls.Add(Kart("Açık Hasar Dosyası", _lblHasar, Color.FromArgb(230, 124, 0)), 4, 0);
        duzen.Controls.Add(kartlar, 0, 0);
        duzen.SetColumnSpan(kartlar, 2);

        // 2. satır: iki grafik
        GrafikHazirla(_pasta, "Aktif Poliçelerin Türe Göre Dağılımı");
        GrafikHazirla(_cubuk, "Türe Göre Toplam Prim (TL)");
        duzen.Controls.Add(_pasta, 0, 1);
        duzen.Controls.Add(_cubuk, 1, 1);

        // 3. satır: yaklaşan / geciken taksitler
        var grup = new GroupControl { Dock = DockStyle.Fill, Text = "Geciken ve 30 gün içinde vadesi gelen taksitler" };
        GridHazirla();
        grup.Controls.Add(_grid);
        _lblGuncelleme.Dock = DockStyle.Bottom;
        _lblGuncelleme.Padding = new Padding(4);
        _lblGuncelleme.Appearance.ForeColor = Color.Gray;
        grup.Controls.Add(_lblGuncelleme);
        duzen.Controls.Add(grup, 0, 2);
        duzen.SetColumnSpan(grup, 2);

        Controls.Add(duzen);
    }

    /// <summary>Renkli bir özet kartı: küçük başlık + büyük değer.</summary>
    private static PanelControl Kart(string baslik, LabelControl deger, Color renk)
    {
        var kart = new PanelControl { Dock = DockStyle.Fill, Margin = new Padding(5), BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
        kart.Appearance.BackColor = renk;
        kart.Appearance.Options.UseBackColor = true;
        kart.LookAndFeel.UseDefaultLookAndFeel = false;
        kart.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;

        var lblBaslik = new LabelControl { Text = baslik, Location = new Point(12, 10), AutoSizeMode = LabelAutoSizeMode.None, Size = new Size(200, 20) };
        lblBaslik.Appearance.ForeColor = Color.White;
        lblBaslik.Appearance.Font = new Font("Segoe UI", 9.5f);

        deger.Location = new Point(12, 36);
        deger.AutoSizeMode = LabelAutoSizeMode.None;
        deger.Size = new Size(200, 60);
        deger.Appearance.ForeColor = Color.White;
        deger.Appearance.Font = new Font("Segoe UI", 15f, FontStyle.Bold);
        deger.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        deger.Appearance.TextOptions.VAlignment = VertAlignment.Top;

        kart.Controls.Add(lblBaslik);
        kart.Controls.Add(deger);
        // Kart genişledikçe yazılar da genişlesin.
        kart.Resize += (_, _) =>
        {
            lblBaslik.Width = kart.Width - 20;
            deger.Width = kart.Width - 20;
        };
        return kart;
    }

    private static void GrafikHazirla(ChartControl grafik, string baslik)
    {
        grafik.Dock = DockStyle.Fill;
        grafik.Margin = new Padding(5);
        grafik.Titles.Add(new ChartTitle { Text = baslik, Font = new Font("Segoe UI", 11f, FontStyle.Bold) });
        grafik.Legend.Visibility = DefaultBoolean.True;
        grafik.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Right;
    }

    private void GridHazirla()
    {
        _grid.Dock = DockStyle.Fill;
        _grid.MainView = _gridView;
        _gridView.OptionsBehavior.Editable = false;
        _gridView.OptionsView.ShowGroupPanel = false;
        _gridView.OptionsView.ShowIndicator = false;
        _gridView.OptionsView.ShowAutoFilterRow = false;
        // Geciken taksitler kırmızı ve kalın görünür.
        _gridView.RowStyle += (_, e) =>
        {
            if (e.RowHandle >= 0 && _gridView.GetRow(e.RowHandle) is TaksitUyarisi { GecikmisMi: true })
            {
                e.Appearance.ForeColor = Color.Firebrick;
                e.Appearance.Font = new Font(e.Appearance.Font, FontStyle.Bold);
            }
        };
    }

    // ---------------- Verileri doldurma ----------------

    private void Yenile()
    {
        try
        {
            DashboardOzeti ozet = _servis.OzetGetir();

            _lblMusteri.Text = ozet.MusteriSayisi.ToString();
            _lblPolice.Text = $"{ozet.AktifPoliceSayisi} / {ozet.AktifPrimToplami:n2} TL";
            _lblTahsilat.Text = $"{ozet.TahsilEdilen:n2} TL";
            _lblGeciken.Text = $"{ozet.GecikenTaksitSayisi} adet / {ozet.GecikenTutar:n2} TL";
            _lblHasar.Text = ozet.AcikHasarSayisi.ToString();

            SeriDoldur(_pasta, ViewType.Pie, "Poliçe sayısı", ozet.TureGorePoliceSayisi, "{A}: {V} ({VP:p0})");
            SeriDoldur(_cubuk, ViewType.Bar, "Prim", ozet.TureGorePrim, "{V:n0}");

            _grid.DataSource = ozet.TaksitUyarilari;
            SutunlariAyarla();
            _lblGuncelleme.Text = $"Son güncelleme: {DateTime.Now:HH:mm:ss}";
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }

    /// <summary>Bir grafiği verilen değerlerle yeniden çizer.</summary>
    private static void SeriDoldur(ChartControl grafik, ViewType tur, string seriAdi, List<GrafikDegeri> degerler, string etiketKalibi)
    {
        grafik.Series.Clear();
        var seri = new Series(seriAdi, tur);
        foreach (GrafikDegeri d in degerler)
            seri.Points.Add(new SeriesPoint(d.Etiket, d.Deger));

        seri.LabelsVisibility = DefaultBoolean.True;
        seri.Label.TextPattern = etiketKalibi;
        if (tur == ViewType.Bar)
        {
            // Çubuk grafikte her tür ayrı renkte olsun.
            ((SideBySideBarSeriesView)seri.View).ColorEach = true;
            grafik.Legend.Visibility = DefaultBoolean.False;
        }
        else
        {
            seri.LegendTextPattern = "{A}";
        }
        grafik.Series.Add(seri);
    }

    private void SutunlariAyarla()
    {
        void Ayarla(string alan, string baslik, string? bicim = null)
        {
            var sutun = _gridView.Columns[alan];
            if (sutun is null) return;
            sutun.Caption = baslik;
            if (bicim is not null)
            {
                sutun.DisplayFormat.FormatType = FormatType.Custom;
                sutun.DisplayFormat.FormatString = bicim;
            }
        }
        Ayarla(nameof(TaksitUyarisi.PoliceNo), "Poliçe No");
        Ayarla(nameof(TaksitUyarisi.Musteri), "Müşteri");
        Ayarla(nameof(TaksitUyarisi.TaksitNo), "Taksit No");
        Ayarla(nameof(TaksitUyarisi.VadeTarihi), "Vade Tarihi", "dd.MM.yyyy");
        Ayarla(nameof(TaksitUyarisi.Tutar), "Tutar (TL)", "n2");
        Ayarla(nameof(TaksitUyarisi.GecikmisMi), "Gecikmiş");
    }
}
