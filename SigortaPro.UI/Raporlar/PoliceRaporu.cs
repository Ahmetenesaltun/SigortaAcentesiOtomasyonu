using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;

namespace SigortaPro.UI.Raporlar;

/// <summary>
/// DevExpress XtraReports ile poliçe listesi raporu. Tasarımcı kullanılmadan, tamamen kodla kurulur:
///   - Rapor başlığı (ReportHeader): başlık, hazırlayan ve tarih
///   - Sayfa başlığı (PageHeader): her sayfada tekrar eden sütun başlıkları
///   - Grup (GroupHeader/GroupFooter): poliçeler türe göre gruplanır, her türün ara toplamı verilir
///   - Detay (Detail): her poliçe bir satır
///   - Rapor sonu (ReportFooter): genel toplam prim ve poliçe sayısı
///   - Sayfa sonu (PageFooter): "Sayfa 1 / 2"
/// Önizleme penceresinden PDF, Excel vb. olarak dışa aktarılabilir.
/// </summary>
public class PoliceRaporu : XtraReport
{
    // A4 yatay sayfanın kullanılabilir genişliğine (yaklaşık 1089 birim) göre sütunlar.
    private static readonly (string Baslik, string Alan, float Genislik, string? Bicim, TextAlignment Hiza)[] Sutunlar =
    {
        ("Poliçe No",  "PoliceNo",        120, null,           TextAlignment.MiddleLeft),
        ("Müşteri",    "Musteri",         170, null,           TextAlignment.MiddleLeft),
        ("Detay",      "Detay",           329, null,           TextAlignment.MiddleLeft),
        ("Başlangıç",  "BaslangicTarihi",  95, "{0:dd.MM.yyyy}", TextAlignment.MiddleCenter),
        ("Bitiş",      "BitisTarihi",      95, "{0:dd.MM.yyyy}", TextAlignment.MiddleCenter),
        ("Durum",      "Durum",           100, null,           TextAlignment.MiddleCenter),
        ("Prim (TL)",  "Prim",            180, "{0:n2}",       TextAlignment.MiddleRight),
    };

    private static readonly Color BaslikRengi = Color.FromArgb(31, 78, 121);
    private const string YaziTipi = "Segoe UI";

    public PoliceRaporu(IList<PoliceRaporSatiri> satirlar, string hazirlayan)
    {
        DataSource = satirlar;
        Landscape = true;
        PaperKind = DXPaperKind.A4;
        Margins = new DXMargins(40, 40, 40, 40);
        Font = new DXFont(YaziTipi, 9);
        DisplayName = "Poliçe Raporu"; // PDF olarak kaydederken önerilen dosya adı

        float genislik = Sutunlar.Sum(s => s.Genislik);

        Bands.AddRange(new Band[]
        {
            new TopMarginBand { HeightF = 40 },
            RaporBasligi(genislik, hazirlayan, satirlar.Count),
            SayfaBasligi(),
            TurGrubu(genislik),
            DetayBandi(),
            TurAraToplami(genislik),
            RaporSonu(genislik),
            SayfaSonu(genislik),
            new BottomMarginBand { HeightF = 40 }
        });
    }

    private static ReportHeaderBand RaporBasligi(float genislik, string hazirlayan, int adet)
    {
        var bant = new ReportHeaderBand { HeightF = 75 };
        bant.Controls.Add(new XRLabel
        {
            Text = "SigortaPro – Poliçe Listesi Raporu",
            BoundsF = new RectangleF(0, 0, genislik, 34),
            Font = new DXFont(YaziTipi, 18, DXFontStyle.Bold),
            ForeColor = BaslikRengi
        });
        bant.Controls.Add(new XRLabel
        {
            Text = $"Hazırlayan: {hazirlayan}   •   Tarih: {DateTime.Now:dd.MM.yyyy HH:mm}   •   Toplam {adet} poliçe",
            BoundsF = new RectangleF(0, 38, genislik, 22),
            ForeColor = Color.DimGray
        });
        return bant;
    }

    /// <summary>Her sayfanın üstünde tekrar eden sütun başlıkları.</summary>
    private static PageHeaderBand SayfaBasligi()
    {
        var bant = new PageHeaderBand { HeightF = 28 };
        float x = 0;
        foreach (var sutun in Sutunlar)
        {
            bant.Controls.Add(new XRLabel
            {
                Text = sutun.Baslik,
                BoundsF = new RectangleF(x, 0, sutun.Genislik, 28),
                BackColor = BaslikRengi,
                ForeColor = Color.White,
                Font = new DXFont(YaziTipi, 9, DXFontStyle.Bold),
                TextAlignment = sutun.Hiza,
                Padding = new PaddingInfo(5, 5, 0, 0)
            });
            x += sutun.Genislik;
        }
        return bant;
    }

    /// <summary>Poliçeleri türe göre gruplar (Kasko, Trafik, Konut, Sağlık).</summary>
    private static GroupHeaderBand TurGrubu(float genislik)
    {
        var bant = new GroupHeaderBand { HeightF = 30 };
        bant.GroupFields.Add(new GroupField("Tur"));
        var etiket = new XRLabel
        {
            BoundsF = new RectangleF(0, 6, genislik, 24),
            Font = new DXFont(YaziTipi, 10, DXFontStyle.Bold),
            ForeColor = BaslikRengi,
            Borders = BorderSide.Bottom,
            BorderColor = BaslikRengi
        };
        etiket.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", "[Tur] + ' Poliçeleri'"));
        bant.Controls.Add(etiket);
        return bant;
    }

    /// <summary>Her poliçe için bir satır. Alanlar veriye "ifade bağlama" (ExpressionBinding) ile bağlanır.</summary>
    private static DetailBand DetayBandi()
    {
        var bant = new DetailBand { HeightF = 24 };
        float x = 0;
        foreach (var sutun in Sutunlar)
        {
            var etiket = new XRLabel
            {
                BoundsF = new RectangleF(x, 0, sutun.Genislik, 24),
                TextAlignment = sutun.Hiza,
                Padding = new PaddingInfo(5, 5, 0, 0),
                Borders = BorderSide.Bottom,
                BorderColor = Color.Gainsboro,
                WordWrap = false
            };
            etiket.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", $"[{sutun.Alan}]"));
            if (sutun.Bicim is not null) etiket.TextFormatString = sutun.Bicim;
            bant.Controls.Add(etiket);
            x += sutun.Genislik;
        }
        return bant;
    }

    /// <summary>Her türün altında: o türdeki poliçe sayısı ve prim ara toplamı.</summary>
    private static GroupFooterBand TurAraToplami(float genislik)
    {
        var bant = new GroupFooterBand { HeightF = 28 };
        float primGenisligi = Sutunlar[^1].Genislik;
        bant.Controls.Add(OzetEtiketi("sumCount([PoliceNo])", "{0} poliçe, ara toplam:",
            new RectangleF(0, 2, genislik - primGenisligi, 24), SummaryRunning.Group, kalin: false));
        bant.Controls.Add(OzetEtiketi("sumSum([Prim])", "{0:n2}",
            new RectangleF(genislik - primGenisligi, 2, primGenisligi, 24), SummaryRunning.Group, kalin: true));
        return bant;
    }

    /// <summary>Raporun en sonunda genel toplam.</summary>
    private static ReportFooterBand RaporSonu(float genislik)
    {
        var bant = new ReportFooterBand { HeightF = 40 };
        float primGenisligi = Sutunlar[^1].Genislik;
        var cizgi = new XRLine { BoundsF = new RectangleF(0, 4, genislik, 4), ForeColor = BaslikRengi, LineWidth = 2 };
        bant.Controls.Add(cizgi);
        bant.Controls.Add(OzetEtiketi("sumCount([PoliceNo])", "GENEL TOPLAM ({0} poliçe):",
            new RectangleF(0, 12, genislik - primGenisligi, 26), SummaryRunning.Report, kalin: true));
        bant.Controls.Add(OzetEtiketi("sumSum([Prim])", "{0:n2} TL",
            new RectangleF(genislik - primGenisligi, 12, primGenisligi, 26), SummaryRunning.Report, kalin: true));
        return bant;
    }

    private static XRLabel OzetEtiketi(string ifade, string bicim, RectangleF konum, SummaryRunning kapsam, bool kalin)
    {
        var etiket = new XRLabel
        {
            BoundsF = konum,
            TextAlignment = TextAlignment.MiddleRight,
            Padding = new PaddingInfo(5, 5, 0, 0),
            Font = new DXFont(YaziTipi, kalin ? 10 : 9, kalin ? DXFontStyle.Bold : DXFontStyle.Regular),
            Summary = new XRSummary { Running = kapsam },
            TextFormatString = bicim
        };
        etiket.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", ifade));
        return etiket;
    }

    private static PageFooterBand SayfaSonu(float genislik)
    {
        var bant = new PageFooterBand { HeightF = 26 };
        bant.Controls.Add(new XRLabel
        {
            Text = "SigortaPro – Yapay Zeka Destekli Sigorta Acentesi Otomasyonu",
            BoundsF = new RectangleF(0, 4, genislik / 2, 20),
            ForeColor = Color.Gray,
            Font = new DXFont(YaziTipi, 8)
        });
        bant.Controls.Add(new XRPageInfo
        {
            PageInfo = PageInfo.NumberOfTotal,
            TextFormatString = "Sayfa {0} / {1}",
            BoundsF = new RectangleF(genislik / 2, 4, genislik / 2, 20),
            TextAlignment = TextAlignment.MiddleRight,
            ForeColor = Color.Gray,
            Font = new DXFont(YaziTipi, 8)
        });
        return bant;
    }
}
