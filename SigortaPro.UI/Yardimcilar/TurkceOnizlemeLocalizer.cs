using DevExpress.XtraPrinting.Localization;

namespace SigortaPro.UI.Yardimcilar;

/// <summary>
/// Rapor önizleme penceresini (ribbon düğmeleri, ipuçları, durum çubuğu) Türkçe yapar.
/// DevExpress'in PreviewLocalizer sınıfından kalıtım alıp GetLocalizedString metodunu override ediyoruz;
/// sözlükte olmayan metinler DevExpress'in kendi (İngilizce) metniyle kalır.
/// </summary>
internal class TurkceOnizlemeLocalizer : PreviewLocalizer
{
    private static readonly Dictionary<PreviewStringId, string> Metinler = MetinleriHazirla();

    public override string GetLocalizedString(PreviewStringId id) =>
        Metinler.TryGetValue(id, out var metin) ? metin : base.GetLocalizedString(id);

    private static Dictionary<PreviewStringId, string> MetinleriHazirla()
    {
        var m = new Dictionary<PreviewStringId, string>
        {
            // Pencere ve sekme başlığı, düğme grupları
            [PreviewStringId.PreviewForm_Caption] = "Rapor Önizleme",
            [PreviewStringId.RibbonPreview_PageText] = "Baskı Önizleme",
            [PreviewStringId.RibbonPreview_PageGroup_Document] = "Belge",
            [PreviewStringId.RibbonPreview_PageGroup_Print] = "Yazdır",
            [PreviewStringId.RibbonPreview_PageGroup_PageSetup] = "Sayfa Yapısı",
            [PreviewStringId.RibbonPreview_PageGroup_Navigation] = "Gezinme",
            [PreviewStringId.RibbonPreview_PageGroup_Zoom] = "Yakınlaştırma",
            [PreviewStringId.RibbonPreview_PageGroup_Background] = "Sayfa Arka Planı",
            [PreviewStringId.RibbonPreview_PageGroup_Export] = "Dışa Aktar",
            [PreviewStringId.RibbonPreview_PageGroup_Close] = "Kapat",

            // Düğme yazıları
            [PreviewStringId.RibbonPreview_Open_Caption] = "Aç",
            [PreviewStringId.RibbonPreview_Save_Caption] = "Kaydet",
            [PreviewStringId.RibbonPreview_Print_Caption] = "Yazdır",
            [PreviewStringId.RibbonPreview_PrintDirect_Caption] = "Hızlı",
            [PreviewStringId.RibbonPreview_Parameters_Caption] = "Parametreler",
            [PreviewStringId.RibbonPreview_Scale_Caption] = "Ölçek",
            [PreviewStringId.RibbonPreview_PageMargins_Caption] = "Kenarlar",
            [PreviewStringId.RibbonPreview_PageOrientation_Caption] = "Yön",
            [PreviewStringId.RibbonPreview_PaperSize_Caption] = "Boyut",
            [PreviewStringId.RibbonPreview_PageSetup_Caption] = "Özel Kenar Boşlukları...",
            [PreviewStringId.RibbonPreview_EditPageHF_Caption] = "Üst/Alt Bilgi",
            [PreviewStringId.RibbonPreview_Find_Caption] = "Bul",
            [PreviewStringId.RibbonPreview_Thumbnails_Caption] = "Sayfalar",
            [PreviewStringId.RibbonPreview_DocumentMap_Caption] = "Harita",
            [PreviewStringId.RibbonPreview_HighlightEditingFields_Caption] = "Alanlar",
            [PreviewStringId.RibbonPreview_ShowFirstPage_Caption] = "İlk Sayfa",
            [PreviewStringId.RibbonPreview_ShowPrevPage_Caption] = "Önceki Sayfa",
            [PreviewStringId.RibbonPreview_ShowNextPage_Caption] = "Sonraki Sayfa",
            [PreviewStringId.RibbonPreview_ShowLastPage_Caption] = "Son Sayfa",
            [PreviewStringId.RibbonPreview_Pointer_Caption] = "İşaretçi",
            [PreviewStringId.RibbonPreview_HandTool_Caption] = "El Aracı",
            [PreviewStringId.RibbonPreview_Magnifier_Caption] = "Büyüteç",
            [PreviewStringId.RibbonPreview_MultiplePages_Caption] = "Çoklu",
            [PreviewStringId.RibbonPreview_ZoomOut_Caption] = "Uzaklaştır",
            [PreviewStringId.RibbonPreview_Zoom_Caption] = "Yakınlık",
            [PreviewStringId.RibbonPreview_ZoomIn_Caption] = "Yakınlaştır",
            [PreviewStringId.RibbonPreview_ZoomExact_Caption] = "Tam:",
            [PreviewStringId.RibbonPreview_FillBackground_Caption] = "Renk",
            [PreviewStringId.RibbonPreview_Watermark_Caption] = "Filigran",
            [PreviewStringId.RibbonPreview_ExportFile_Caption] = "Dışa Aktar",
            [PreviewStringId.RibbonPreview_SendFile_Caption] = "E-posta",
            [PreviewStringId.RibbonPreview_ClosePreview_Caption] = "Kapat",
            [PreviewStringId.RibbonPreview_Customize_Caption] = "Seçenekler",

            // İpucu başlıkları (fare düğmenin üzerinde beklerken)
            [PreviewStringId.RibbonPreview_Open_STipTitle] = "Aç (Ctrl + O)",
            [PreviewStringId.RibbonPreview_Save_STipTitle] = "Kaydet (Ctrl + S)",
            [PreviewStringId.RibbonPreview_Print_STipTitle] = "Yazdır (Ctrl+P)",
            [PreviewStringId.RibbonPreview_PrintDirect_STipTitle] = "Hızlı Yazdır",
            [PreviewStringId.RibbonPreview_Parameters_STipTitle] = "Parametreler",
            [PreviewStringId.RibbonPreview_Scale_STipTitle] = "Ölçek",
            [PreviewStringId.RibbonPreview_PageMargins_STipTitle] = "Kenar Boşlukları",
            [PreviewStringId.RibbonPreview_PageOrientation_STipTitle] = "Sayfa Yönlendirmesi",
            [PreviewStringId.RibbonPreview_PaperSize_STipTitle] = "Sayfa Boyutu",
            [PreviewStringId.RibbonPreview_PageSetup_STipTitle] = "Sayfa Yapısı",
            [PreviewStringId.RibbonPreview_PageGroup_PageSetup_STipTitle] = "Sayfa Yapısı",
            [PreviewStringId.RibbonPreview_EditPageHF_STipTitle] = "Üst ve Alt Bilgi",
            [PreviewStringId.RibbonPreview_Find_STipTitle] = "Bul",
            [PreviewStringId.RibbonPreview_Thumbnails_STipTitle] = "Küçük Resimler",
            [PreviewStringId.RibbonPreview_DocumentMap_STipTitle] = "Belge Haritası",
            [PreviewStringId.RibbonPreview_HighlightEditingFields_STipTitle] = "Düzenleme Alanlarını Vurgula",
            [PreviewStringId.RibbonPreview_ShowFirstPage_STipTitle] = "İlk Sayfa (Home)",
            [PreviewStringId.RibbonPreview_ShowPrevPage_STipTitle] = "Önceki Sayfa (Sol Ok)",
            [PreviewStringId.RibbonPreview_ShowNextPage_STipTitle] = "Sonraki Sayfa (Sağ Ok)",
            [PreviewStringId.RibbonPreview_ShowLastPage_STipTitle] = "Son Sayfa (End)",
            [PreviewStringId.RibbonPreview_Pointer_STipTitle] = "Fare İşaretçisi",
            [PreviewStringId.RibbonPreview_HandTool_STipTitle] = "El Aracı",
            [PreviewStringId.RibbonPreview_Magnifier_STipTitle] = "Büyüteç",
            [PreviewStringId.RibbonPreview_MultiplePages_STipTitle] = "Çoklu Sayfa Görünümü",
            [PreviewStringId.RibbonPreview_ZoomOut_STipTitle] = "Uzaklaştır",
            [PreviewStringId.RibbonPreview_Zoom_STipTitle] = "Yakınlaştırma",
            [PreviewStringId.RibbonPreview_ZoomIn_STipTitle] = "Yakınlaştır",
            [PreviewStringId.RibbonPreview_FillBackground_STipTitle] = "Arka Plan Rengi",
            [PreviewStringId.RibbonPreview_Watermark_STipTitle] = "Filigran",
            [PreviewStringId.RibbonPreview_ExportFile_STipTitle] = "Dışa Aktar...",
            [PreviewStringId.RibbonPreview_SendFile_STipTitle] = "E-postayla Gönder...",
            [PreviewStringId.RibbonPreview_ClosePreview_STipTitle] = "Baskı Önizlemeyi Kapat",
            [PreviewStringId.RibbonPreview_Customize_STipTitle] = "Seçenekler",

            // İpucu açıklamaları
            [PreviewStringId.RibbonPreview_Open_STipContent] = "Bir belge açar.",
            [PreviewStringId.RibbonPreview_Save_STipContent] = "Belgeyi kaydeder.",
            [PreviewStringId.RibbonPreview_Print_STipContent] = "Yazdırmadan önce yazıcıyı, kopya sayısını ve diğer seçenekleri belirleyin.",
            [PreviewStringId.RibbonPreview_PrintDirect_STipContent] = "Belgeyi değişiklik yapmadan doğrudan varsayılan yazıcıya gönderir.",
            [PreviewStringId.RibbonPreview_Parameters_STipContent] = "Rapor parametrelerini girmek için Parametreler bölmesini açar.",
            [PreviewStringId.RibbonPreview_Scale_STipContent] = "Çıktıyı gerçek boyutunun bir yüzdesine büyütür veya küçültür.",
            [PreviewStringId.RibbonPreview_PageMargins_STipContent] = "Belgenin kenar boşluklarını seçin.",
            [PreviewStringId.RibbonPreview_PageOrientation_STipContent] = "Sayfaları dikey ve yatay düzen arasında değiştirir.",
            [PreviewStringId.RibbonPreview_PaperSize_STipContent] = "Belgenin kâğıt boyutunu seçin.",
            [PreviewStringId.RibbonPreview_PageSetup_STipContent] = "Sayfa Yapısı penceresini açar.",
            [PreviewStringId.RibbonPreview_PageGroup_PageSetup_STipContent] = "Sayfa Yapısı penceresini açar.",
            [PreviewStringId.RibbonPreview_EditPageHF_STipContent] = "Belgenin üst ve alt bilgisini düzenler.",
            [PreviewStringId.RibbonPreview_Find_STipContent] = "Belgede metin aramak için Bul penceresini açar.",
            [PreviewStringId.RibbonPreview_Thumbnails_STipContent] = "Belgede gezinmek için sayfaların küçük resimlerini gösterir.",
            [PreviewStringId.RibbonPreview_DocumentMap_STipContent] = "Belgenin yapısında gezinmeyi sağlayan Belge Haritasını açar.",
            [PreviewStringId.RibbonPreview_HighlightEditingFields_STipContent] = "Düzenlenebilir alanları vurgular.",
            [PreviewStringId.RibbonPreview_ShowFirstPage_STipContent] = "Belgenin ilk sayfasına gider.",
            [PreviewStringId.RibbonPreview_ShowPrevPage_STipContent] = "Belgenin önceki sayfasına gider.",
            [PreviewStringId.RibbonPreview_ShowNextPage_STipContent] = "Belgenin sonraki sayfasına gider.",
            [PreviewStringId.RibbonPreview_ShowLastPage_STipContent] = "Belgenin son sayfasına gider.",
            [PreviewStringId.RibbonPreview_Pointer_STipContent] = "Fare işaretçisini gösterir.",
            [PreviewStringId.RibbonPreview_HandTool_STipContent] = "Sayfaları elle kaydırmak için El aracını açar.",
            [PreviewStringId.RibbonPreview_Magnifier_STipContent] = "Bir kez tıklamak sayfanın tamamını, ikinci tıklama %100 boyutu gösterir.",
            [PreviewStringId.RibbonPreview_MultiplePages_STipContent] = "Önizlemede sayfaların nasıl dizileceğini seçin.",
            [PreviewStringId.RibbonPreview_ZoomOut_STipContent] = "Sayfanın daha fazlasını görmek için uzaklaştırır.",
            [PreviewStringId.RibbonPreview_Zoom_STipContent] = "Önizlemenin yakınlaştırma düzeyini değiştirir.",
            [PreviewStringId.RibbonPreview_ZoomIn_STipContent] = "Belgeye yakından bakmak için yakınlaştırır.",
            [PreviewStringId.RibbonPreview_FillBackground_STipContent] = "Sayfaların arka plan rengini seçin.",
            [PreviewStringId.RibbonPreview_Watermark_STipContent] = "Sayfa içeriğinin arkasına soluk bir yazı veya resim ekler.",
            [PreviewStringId.RibbonPreview_ExportFile_STipContent] = "Belgeyi seçilen biçimde bir dosyaya kaydeder.",
            [PreviewStringId.RibbonPreview_SendFile_STipContent] = "Belgeyi seçilen biçime çevirip e-postaya ekler.",
            [PreviewStringId.RibbonPreview_ClosePreview_STipContent] = "Baskı önizlemesini kapatır.",
            [PreviewStringId.RibbonPreview_Customize_STipContent] = "Yazdırma seçeneklerini değiştirmek için Seçenekler penceresini açar.",

            // Sayfa yönü ve kenar boşluğu seçenekleri
            [PreviewStringId.RibbonPreview_GalleryItem_PageOrientationPortrait_Caption] = "Dikey",
            [PreviewStringId.RibbonPreview_GalleryItem_PageOrientationLandscape_Caption] = "Yatay",
            [PreviewStringId.RibbonPreview_GalleryItem_PageMarginsNormal_Caption] = "Normal",
            [PreviewStringId.RibbonPreview_GalleryItem_PageMarginsNarrow_Caption] = "Dar",
            [PreviewStringId.RibbonPreview_GalleryItem_PageMarginsModerate_Caption] = "Orta",
            [PreviewStringId.RibbonPreview_GalleryItem_PageMarginsWide_Caption] = "Geniş",
            [PreviewStringId.RibbonPreview_GalleryItem_PageMarginsNormal_Description] = "Normal",
            [PreviewStringId.RibbonPreview_GalleryItem_PageMarginsNarrow_Description] = "Dar",
            [PreviewStringId.RibbonPreview_GalleryItem_PageMarginsModerate_Description] = "Orta",
            [PreviewStringId.RibbonPreview_GalleryItem_PageMarginsWide_Description] = "Geniş",
            [PreviewStringId.RibbonPreview_GalleryItem_PageMargins_Description] = "Üst:\t\t{0}\t\tAlt:\t\t{1}\r\nSol:\t\t {2}\t\tSağ:\t\t   {3}",

            // Alt durum çubuğu
            [PreviewStringId.SB_PageOfPages] = "Sayfa {0} / {1}",
            [PreviewStringId.SB_PageInfo] = "{0} / {1}",
            [PreviewStringId.SB_ZoomFactor] = "Yakınlaştırma: ",
            [PreviewStringId.SB_PageNone] = "Yok",
            [PreviewStringId.SB_PageOfPagesHint] = "Belgedeki sayfa numarası. Sayfaya Git penceresi için tıklayın.",
            [PreviewStringId.SB_TTip_Stop] = "Durdur",
        };

        // Dışa aktarma ve e-posta menüsündeki dosya biçimleri (her biçim için aynı kalıp)
        var bicimler = new (string Ad, string Yazi, string Aciklama)[]
        {
            ("Pdf", "PDF Dosyası", "Adobe PDF belgesi"),
            ("Htm", "HTML Dosyası", "Web sayfası"),
            ("Mht", "MHT Dosyası", "Tek dosyalık web sayfası"),
            ("Rtf", "RTF Dosyası", "Zengin metin biçimi"),
            ("Docx", "DOCX Dosyası", "Microsoft Word belgesi"),
            ("Xls", "XLS Dosyası", "Microsoft Excel 2000-2003 çalışma kitabı"),
            ("Xlsx", "XLSX Dosyası", "Microsoft Excel çalışma kitabı"),
            ("Csv", "CSV Dosyası", "Virgülle ayrılmış değerler"),
            ("Txt", "Metin Dosyası", "Düz metin"),
            ("Graphic", "Resim Dosyası", "PNG, JPEG, SVG, BMP, EMF, WMF, TIFF, GIF"),
            ("Xps", "XPS Dosyası", "XPS"),
        };
        foreach (var (ad, yazi, aciklama) in bicimler)
        {
            string kisa = ad == "Graphic" ? "Resim" : ad == "Txt" ? "Metin" : ad.ToUpperInvariant();
            Ekle(m, $"RibbonPreview_Export{ad}_Caption", yazi);
            Ekle(m, $"RibbonPreview_Send{ad}_Caption", yazi);
            Ekle(m, $"RibbonPreview_Export{ad}_Description", aciklama);
            Ekle(m, $"RibbonPreview_Send{ad}_Description", aciklama);
            Ekle(m, $"RibbonPreview_Export{ad}_STipTitle", $"{kisa} olarak dışa aktar");
            Ekle(m, $"RibbonPreview_Send{ad}_STipTitle", $"{kisa} olarak e-postayla gönder");
            Ekle(m, $"RibbonPreview_Export{ad}_STipContent", $"Belgeyi {kisa} biçiminde bir dosyaya kaydeder.");
            Ekle(m, $"RibbonPreview_Send{ad}_STipContent", $"Belgeyi {kisa} biçimine çevirip e-postaya ekler.");
        }
        return m;
    }

    /// <summary>Anahtar bu DevExpress sürümünde varsa sözlüğe ekler (bazı biçimlerin e-posta anahtarı yok).</summary>
    private static void Ekle(Dictionary<PreviewStringId, string> m, string anahtar, string metin)
    {
        if (Enum.TryParse(anahtar, out PreviewStringId id))
            m[id] = metin;
    }
}
