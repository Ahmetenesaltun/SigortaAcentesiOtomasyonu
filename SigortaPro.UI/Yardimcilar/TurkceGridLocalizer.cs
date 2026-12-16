using DevExpress.XtraGrid.Localization;

namespace SigortaPro.UI.Yardimcilar;

/// <summary>GridControl'ün arama panelindeki yazıları Türkçe yapar (Find -> Ara).</summary>
internal class TurkceGridLocalizer : GridLocalizer
{
    public override string GetLocalizedString(GridStringId id) => id switch
    {
        GridStringId.FindControlFindButton => "Ara",
        GridStringId.FindControlClearButton => "Temizle",
        _ => base.GetLocalizedString(id)
    };
}
