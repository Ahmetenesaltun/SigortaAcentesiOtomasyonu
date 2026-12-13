using Microsoft.EntityFrameworkCore;
using SigortaPro.Entities;
using SigortaPro.Entities.Enums;

namespace SigortaPro.DataAccess;

/// <summary>
/// Veritabanı ilk oluşturulduğunda eklenecek örnek veriler (demo için).
/// Tüm kişiler ve numaralar hayalidir.
/// </summary>
internal static class SeedData
{
    public static void Ekle(ModelBuilder modelBuilder)
    {
        // Şifreler SHA-256 ile özetlenmiş halde saklanır.
        // Demo şifreleri: admin -> "admin123", personel -> "personel123"
        modelBuilder.Entity<Personel>().HasData(
            new Personel
            {
                Id = 1, Ad = "Sistem", Soyad = "Yöneticisi", TcKimlikNo = "12345678950",
                Telefon = "05550000001", Eposta = "admin@sigortapro.local",
                KullaniciAdi = "admin", Rol = Rol.Yonetici,
                SifreHash = "240BE518FABD2724DDB6F04EEB1DA5967448D7E831C08C8FA822809F74C720A9"
            },
            new Personel
            {
                Id = 2, Ad = "Deniz", Soyad = "Kaya", TcKimlikNo = "23456789138",
                Telefon = "05550000002", Eposta = "personel@sigortapro.local",
                KullaniciAdi = "personel", Rol = Rol.Personel,
                SifreHash = "6A2404186583FBC93043A017AE53F020542036914FC2FD837A3ECA0D1667049D"
            });

        modelBuilder.Entity<Musteri>().HasData(
            new Musteri
            {
                Id = 1, Ad = "Ayşe", Soyad = "Yılmaz", TcKimlikNo = "34567891238",
                Telefon = "05321112233", Eposta = "ayse.yilmaz@ornek.com",
                Adres = "Kadıköy / İstanbul", KayitTarihi = new DateTime(2026, 11, 1)
            },
            new Musteri
            {
                Id = 2, Ad = "Mehmet", Soyad = "Demir", TcKimlikNo = "45678912316",
                Telefon = "05334445566", Eposta = "mehmet.demir@ornek.com",
                Adres = "Çankaya / Ankara", KayitTarihi = new DateTime(2026, 11, 15)
            },
            new Musteri
            {
                Id = 3, Ad = "Zeynep", Soyad = "Çelik", TcKimlikNo = "56789123416",
                Telefon = "05427778899", Adres = "Bornova / İzmir",
                KayitTarihi = new DateTime(2026, 12, 1)
            });

        modelBuilder.Entity<Arac>().HasData(
            new Arac
            {
                Id = 1, Plaka = "34ABC123", Marka = "Toyota", Model = "Corolla",
                Yil = 2020, AracTipi = AracTipi.Otomobil, Deger = 1_200_000m, MusteriId = 1
            },
            new Arac
            {
                Id = 2, Plaka = "06XYZ456", Marka = "Ford", Model = "Transit",
                Yil = 2015, AracTipi = AracTipi.Kamyonet, Deger = 900_000m, MusteriId = 2
            });

        // Prim'in setter'ı private olduğundan poliçeler anonim nesne ile eklenir.
        // Primler, sınıflardaki PrimHesapla() formülleriyle önceden hesaplandı.
        modelBuilder.Entity<KaskoPolicesi>().HasData(new
        {
            Id = 1, PoliceNo = "KSK-2026-0001", MusteriId = 1, AracId = 1, HasarsizlikKademesi = 2,
            BaslangicTarihi = new DateTime(2026, 12, 1), BitisTarihi = new DateTime(2027, 12, 1),
            Prim = 27_600m, Durum = PoliceDurumu.Aktif   // 1.200.000 x %2,5 x 1,15 (yaş) x 0,80 (kademe)
        });
        modelBuilder.Entity<TrafikPolicesi>().HasData(new
        {
            Id = 2, PoliceNo = "TRF-2026-0001", MusteriId = 2, AracId = 2, HasarsizlikKademesi = 1,
            BaslangicTarihi = new DateTime(2026, 11, 20), BitisTarihi = new DateTime(2027, 11, 20),
            Prim = 4_050m, Durum = PoliceDurumu.Aktif    // 4.500 (kamyonet) x 0,90 (kademe)
        });
        modelBuilder.Entity<KonutPolicesi>().HasData(new
        {
            Id = 3, PoliceNo = "KNT-2026-0001", MusteriId = 1, Metrekare = 120, BinaYasi = 15, DepremBolgesi = 1,
            BaslangicTarihi = new DateTime(2026, 11, 1), BitisTarihi = new DateTime(2027, 11, 1),
            Prim = 5_175m, Durum = PoliceDurumu.Aktif    // 120 x 25 x 1,15 (bina yaşı) x 1,50 (deprem)
        });
        modelBuilder.Entity<SaglikPolicesi>().HasData(new
        {
            Id = 4, PoliceNo = "SGL-2026-0001", MusteriId = 3, SigortaliYasi = 45, KronikHastalikVarMi = false,
            BaslangicTarihi = new DateTime(2026, 12, 1), BitisTarihi = new DateTime(2027, 12, 1),
            Prim = 7_500m, Durum = PoliceDurumu.Aktif    // 5.000 x 1,50 (40-59 yaş)
        });

        // Kasko poliçesi 4 eşit taksit
        modelBuilder.Entity<Odeme>().HasData(
            new Odeme { Id = 1, PoliceId = 1, TaksitNo = 1, Tutar = 6_900m, VadeTarihi = new DateTime(2026, 12, 1), OdendiMi = true, OdemeTarihi = new DateTime(2026, 12, 1) },
            new Odeme { Id = 2, PoliceId = 1, TaksitNo = 2, Tutar = 6_900m, VadeTarihi = new DateTime(2027, 1, 1), OdendiMi = false },
            new Odeme { Id = 3, PoliceId = 1, TaksitNo = 3, Tutar = 6_900m, VadeTarihi = new DateTime(2027, 2, 1), OdendiMi = false },
            new Odeme { Id = 4, PoliceId = 1, TaksitNo = 4, Tutar = 6_900m, VadeTarihi = new DateTime(2027, 3, 1), OdendiMi = false },
            // Trafik poliçesi tek çekim
            new Odeme { Id = 5, PoliceId = 2, TaksitNo = 1, Tutar = 4_050m, VadeTarihi = new DateTime(2026, 11, 20), OdendiMi = true, OdemeTarihi = new DateTime(2026, 11, 20) });

        modelBuilder.Entity<HasarDosyasi>().HasData(
            new HasarDosyasi
            {
                Id = 1, PoliceId = 1, Tarih = new DateTime(2026, 12, 8), TahminiTutar = 18_000m,
                Durum = HasarDurumu.Acik,
                Aciklama = "Kavşakta kırmızı ışıkta beklerken arkadan gelen araç çarptı. " +
                           "Arka tampon ve bagaj kapağı hasarlı, stop lambası kırıldı. Yaralanan yok, tutanak tutuldu."
            });
    }
}
