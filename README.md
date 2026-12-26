# SigortaPro – Yapay Zeka Destekli Sigorta Acentesi Otomasyonu

Sigorta acentelerinin müşteri, araç, poliçe, ödeme ve hasar süreçlerini yönetmesi için geliştirilmiş bir Windows masaüstü uygulamasıdır.
Hasar dosyaları yapay zeka ile özetlenir ve risk seviyesi (Düşük / Orta / Yüksek) belirlenir.
Nesne Tabanlı Programlama dersi dönem projesi olarak geliştirilmiştir.

## Özellikler
- **Rollü giriş:** Yönetici ve Personel. Kayıt silme yetkisi sadece yöneticidedir. Şifreler SHA-256 özeti olarak saklanır.
- **Müşteri ve araç yönetimi:** ekleme, düzenleme, silme, arama (DevExpress GridControl + LayoutControl).
- **Poliçe yönetimi:** Kasko, Trafik, Konut ve Sağlık poliçeleri. Form seçilen türe göre değişir, **prim otomatik hesaplanır**, poliçe numarası otomatik verilir.
- **Poliçe yenileme:** süresi dolan veya 30 gün içinde dolacak poliçeler listelenir; seçilen poliçe tek tıkla, yeni numara ve güncel primle bir yıllığına yenilenir. Eski poliçe geçmiş kaydı olarak kalır.
- **Ödeme / taksit:** primi taksitlere bölme, taksit ödeme; vadesi geçen taksitler kırmızı, ödenenler yeşil gösterilir.
- **Hasar dosyaları:** hasar kaydı ve durumu (Açık, İnceleniyor, Onaylandı, Reddedildi).
- **Yapay zeka ile hasar analizi:** açıklamanın özeti ve risk seviyesi tek tıkla çıkarılır ve kaydedilir.
- **Poliçe raporu (XtraReports):** türe göre gruplanmış liste, ara ve genel toplam; PDF olarak dışa aktarılabilir.
- **Gösterge paneli:** girişte açılır; müşteri, aktif poliçe, tahsilat, geciken taksit ve açık hasar özeti, poliçe türlerine göre pasta ve çubuk grafik, vadesi yaklaşan taksitler.
- **Excel'e aktarma:** müşteri, araç, poliçe, taksit ve hasar listeleri `.xlsx` dosyasına yazılır. Veriler SQL Server'da kalır; Excel yalnızca çıktıdır.
- **Kurulum dosyası:** Inno Setup ile hazırlanan tek dosyalık setup (.exe).
- **Girdi doğrulama ve anlamlı hata mesajları:** TC kimlik no, telefon, e-posta, plaka, tarih ve tutar kontrolleri; tüm hatalar tek mesajda listelenir.

## Kullanılan Teknolojiler
| Alan | Teknoloji |
|---|---|
| Dil / platform | C#, Windows Forms, .NET 10 |
| Arayüz | DevExpress WinForms 26.1 (Ribbon, GridControl, LayoutControl, XtraReports, ChartControl, XtraMessageBox) |
| Veritabanı | SQL Server LocalDB + Entity Framework Core 10 (Code First, migration) |
| Yapay zeka | Google Gemini API (`HttpClient`) + yedek olarak yerel model: Ollama ile Gemma (`gemma4:e4b`) |
| Kurulum dosyası | Inno Setup 6 |

## Proje Yapısı (Katmanlı Mimari)
| Proje | Görevi |
|---|---|
| **SigortaPro.Entities** | Veri sınıfları: `Kisi` → `Musteri`, `Personel`; `Police` → `KaskoPolicesi`, `TrafikPolicesi`, `KonutPolicesi`, `SaglikPolicesi`; `Arac`, `Odeme`, `HasarDosyasi` |
| **SigortaPro.DataAccess** | `SigortaDbContext`, tablo ayarları, migration, örnek veriler, generic `IRepository<T>` / `Repository<T>` |
| **SigortaPro.Business** | Servisler, iş kuralları, doğrulama, özel hata sınıfları, yapay zeka servisleri |
| **SigortaPro.UI** | DevExpress formları, gösterge paneli, rapor ve Excel'e aktarma |

Bağımlılık yönü: `UI → Business → DataAccess → Entities`. Arayüz veritabanına doğrudan erişmez.

### Veritabanı tabloları
`Musteriler`, `Personeller`, `Araclar`, `Policeler` (dört poliçe türü tek tabloda, TPH), `Odemeler`, `HasarDosyalari`.
İlişkiler: Müşteri → Araç, Müşteri → Poliçe, Araç → Kasko/Trafik poliçesi, Poliçe → Ödeme, Poliçe → Hasar dosyası.
Yenilenen poliçe, önceki poliçesini `OncekiPoliceId` alanında tutar.

## OOP Kavramları Nerede?
| Kavram | Örnek |
|---|---|
| Kapsülleme | `Kisi` (Ad/Soyad property'leri), `Police.Prim` (`private set`, sadece `PrimiGuncelle()` ile değişir) |
| Kalıtım | `Kisi` → `Musteri`, `Personel`; `Police` → `AracPolicesi` → `KaskoPolicesi`, `TrafikPolicesi` |
| Çok biçimlilik | Her poliçe türü `PrimHesapla()` ve `OzelAlanlariKopyala()` (yenileme) metotlarını override eder; servisler `Dogrula()` metodunu override eder |
| Abstract class | `Kisi`, `Police`, `ServisTemeli<T>`, `SigortaProException`, `YapayZekaServisiTemeli` |
| Interface | `IPrimHesaplanabilir`, `IRepository<T>`, `IYapayZekaServisi` |
| Generic yapılar | `Repository<T>`, `ServisTemeli<T>`, ana formdaki `FormuAc<T>()` |
| Koleksiyonlar / LINQ | `OzetServisi` (Count, Sum, GroupBy), listeleme, filtreleme, rapor satırları, taksit toplamları |
| Hata yönetimi | `DogrulamaException`, `IsKuraliException`, `KayitBulunamadiException`, `YapayZekaException` + `try/catch` |

### Yapay zeka mimarisi
`HasarServisi` sadece `IYapayZekaServisi` interface'ini bilir. Üç sınıf bu interface'i uygular:
- `GeminiServisi`: Gemini API'yi çağırır; ayarlardaki modeller sırayla denenir (bir model meşgulse sonrakine geçilir).
- `OllamaServisi`: bilgisayardaki yerel modeli çağırır; internet gerekmez, veri bilgisayardan çıkmaz.
- `YedekliYapayZekaServisi`: önce Gemini'yi, olmazsa yerel modeli dener.

## Kurulum Dosyası ile Kurulum (kullanmak için)
1. `SigortaPro_Kurulum.exe` dosyasını çalıştırın ve adımları izleyin. .NET dosyanın içindedir, yönetici izni gerekmez.
2. Bilgisayarda **SQL Server LocalDB** bulunmalıdır; yoksa kurulum uyarır.
3. Program ilk açılışta veritabanını ve demo verilerini kendisi oluşturur.

Yapay zeka analizi için `%LOCALAPPDATA%\Programs\SigortaPro\appsettings.json` dosyasına Gemini anahtarı yazılmalı ya da Ollama kurulu olmalıdır.
Kurulum dosyası boyutu nedeniyle depoda yoktur. Üretmek için depo klasöründe (Inno Setup 6 kurulu olmalı):
```powershell
dotnet publish SigortaPro.UI -c Release -r win-x64 --self-contained true -o Kurulum/yayin
```
Ardından `Kurulum\SigortaPro.iss` dosyası Inno Setup ile derlenir; çıktı `Kurulum\Cikti` klasörüne yazılır.

## Kaynak Koddan Kurulum (geliştirmek için)
### Gerekenler
1. **Visual Studio 2022 veya üstü**, ".NET masaüstü geliştirme" iş yüküyle (.NET 10 SDK).
2. **SQL Server LocalDB** (Visual Studio ile birlikte gelir).
3. **DevExpress 26.1** (30 günlük deneme sürümü yeterli): https://www.devexpress.com/products/try/
   Kurulumda en az **WinForms Controls** ve **Reporting for WinForms** seçilmelidir. Kurulum, paketlerin geleceği yerel NuGet kaynağını ("DevExpress 26.1 Local") kendisi ekler.
4. *(İsteğe bağlı)* **Gemini API anahtarı**: https://aistudio.google.com/apikey (ücretsiz).
5. *(İsteğe bağlı)* **Ollama** ve yerel model: https://ollama.com kurulduktan sonra `ollama pull gemma4:e4b`.

Yapay zeka için 4 ve 5'ten en az biri gerekir. İkisi de varsa önce Gemini kullanılır, cevap alınamazsa yerel modele geçilir.

### Adımlar
1. Depoyu indirin:
   ```powershell
   git clone https://github.com/Ahmetenesaltun/SigortaAcentesiOtomasyonu.git
   ```
2. Ayar dosyasını oluşturun: `SigortaPro.UI\appsettings.example.json` dosyasını aynı klasöre **`appsettings.json`** adıyla kopyalayın.
   ```powershell
   Copy-Item SigortaPro.UI\appsettings.example.json SigortaPro.UI\appsettings.json
   ```
   Gemini kullanılacaksa `"ApiKey"` değerine anahtarı yapıştırın. Bu dosya `.gitignore`'dadır; anahtar GitHub'a gitmez.
3. `SigortaPro.sln` dosyasını Visual Studio'da açın ve **F5** ile çalıştırın (başlangıç projesi `SigortaPro.UI`).
   Veritabanı, tablolar ve örnek veriler **ilk açılışta otomatik oluşur**. Elle oluşturmak isteyenler `dotnet ef database update --project SigortaPro.DataAccess` komutunu kullanabilir (`dotnet-ef` aracı gerekir).

### Demo kullanıcıları
| Kullanıcı adı | Şifre | Rol |
|---|---|---|
| `admin` | `admin123` | Yönetici |
| `personel` | `personel123` | Personel (silme yetkisi yok) |

## Notlar
- DevExpress deneme sürümünde açılışta "Trial Version" penceresi ve raporlarda deneme damgası görünür; bu normaldir.
- **Program (ve Visual Studio) yönetici olarak çalıştırılmamalıdır.** Yönetici olarak açılınca LocalDB başlatılamaz ve "Veritabanına bağlanılamadı" hatası çıkar; normal çift tıklamayla açın.
- Hata sürerse LocalDB'nin kurulu olduğu ve `appsettings.json` dosyasının bulunduğu kontrol edilmelidir.
- Bu projenin geliştirilmesinde yapay zeka (Claude) desteği alınmıştır.
