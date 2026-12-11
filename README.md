# SigortaPro – Yapay Zeka Destekli Sigorta Acentesi Otomasyonu

Sigorta acentelerinin müşteri, poliçe, ödeme ve hasar süreçlerini yönetmesi için geliştirilmiş bir masaüstü uygulamasıdır.
Nesne Tabanlı Programlama dersi dönem projesi olarak geliştirilmektedir.

## Kullanılan Teknolojiler
- C# / Windows Forms (.NET 10)
- DevExpress
- SQL Server LocalDB + Entity Framework Core
- Yapay zeka entegrasyonu (geliştirme aşamasında)

## Proje Yapısı (Katmanlı Mimari)
| Proje | Görevi |
|---|---|
| **SigortaPro.Entities** | Veri sınıfları (Müşteri, Poliçe, Hasar…) |
| **SigortaPro.DataAccess** | Veritabanı erişimi (EF Core) |
| **SigortaPro.Business** | İş kuralları, prim hesaplama, doğrulama |
| **SigortaPro.UI** | Kullanıcı arayüzü (DevExpress formları) |

Bağımlılık yönü: `UI → Business → DataAccess → Entities`

## Kurulum
(Proje ilerledikçe eklenecek)
