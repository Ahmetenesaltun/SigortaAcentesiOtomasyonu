using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using SigortaPro.Entities.Enums;

namespace SigortaPro.UI.Yardimcilar;

/// <summary>
/// Enum değerlerinin ekranda Türkçe görünmesi için açılır liste öğeleri.
/// Hem formlardaki açılır kutularda hem de tablolardaki sütunlarda kullanılır.
/// </summary>
internal static class EnumMetinleri
{
    public static void AracTipleriniDoldur(RepositoryItemImageComboBox liste)
    {
        liste.Items.Clear();
        liste.Items.Add(new ImageComboBoxItem("Otomobil", AracTipi.Otomobil));
        liste.Items.Add(new ImageComboBoxItem("Motosiklet", AracTipi.Motosiklet));
        liste.Items.Add(new ImageComboBoxItem("Kamyonet", AracTipi.Kamyonet));
        liste.Items.Add(new ImageComboBoxItem("Kamyon", AracTipi.Kamyon));
        liste.Items.Add(new ImageComboBoxItem("Otobüs", AracTipi.Otobus));
    }

    public static void PoliceDurumlariniDoldur(RepositoryItemImageComboBox liste)
    {
        liste.Items.Clear();
        liste.Items.Add(new ImageComboBoxItem("Aktif", PoliceDurumu.Aktif));
        liste.Items.Add(new ImageComboBoxItem("Süresi Doldu", PoliceDurumu.SuresiDoldu));
        liste.Items.Add(new ImageComboBoxItem("İptal Edildi", PoliceDurumu.IptalEdildi));
    }

    public static void HasarDurumlariniDoldur(RepositoryItemImageComboBox liste)
    {
        liste.Items.Clear();
        liste.Items.Add(new ImageComboBoxItem("Açık", HasarDurumu.Acik));
        liste.Items.Add(new ImageComboBoxItem("İnceleniyor", HasarDurumu.Inceleniyor));
        liste.Items.Add(new ImageComboBoxItem("Onaylandı", HasarDurumu.Onaylandi));
        liste.Items.Add(new ImageComboBoxItem("Reddedildi", HasarDurumu.Reddedildi));
    }

    public static void RiskSeviyeleriniDoldur(RepositoryItemImageComboBox liste)
    {
        liste.Items.Clear();
        liste.Items.Add(new ImageComboBoxItem("Düşük", RiskSeviyesi.Dusuk));
        liste.Items.Add(new ImageComboBoxItem("Orta", RiskSeviyesi.Orta));
        liste.Items.Add(new ImageComboBoxItem("Yüksek", RiskSeviyesi.Yuksek));
    }
}
