using DevExpress.XtraEditors.Controls;

namespace SigortaPro.UI.Yardimcilar;

/// <summary>
/// DevExpress mesaj kutusu butonlarını Türkçe yapar (Yes -> Evet, No -> Hayır...).
/// DevExpress'in Localizer sınıfından kalıtım alıp metodu override ediyoruz.
/// </summary>
internal class TurkceLocalizer : Localizer
{
    public override string GetLocalizedString(StringId id) => id switch
    {
        StringId.XtraMessageBoxOkButtonText => "Tamam",
        StringId.XtraMessageBoxCancelButtonText => "İptal",
        StringId.XtraMessageBoxYesButtonText => "Evet",
        StringId.XtraMessageBoxNoButtonText => "Hayır",
        StringId.XtraMessageBoxAbortButtonText => "Durdur",
        StringId.XtraMessageBoxRetryButtonText => "Yeniden Dene",
        StringId.XtraMessageBoxIgnoreButtonText => "Yoksay",
        _ => base.GetLocalizedString(id)
    };
}
