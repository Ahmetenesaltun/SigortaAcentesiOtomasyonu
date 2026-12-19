using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using SigortaPro.Business.Exceptions;
using SigortaPro.DataAccess;
using SigortaPro.Entities;

namespace SigortaPro.Business.YapayZeka;

/// <summary>
/// Google Gemini API'sini HttpClient ile çağırır.
/// appsettings.json'daki model listesi sırayla denenir: bir model meşgulse (503) ya da kapatılmışsa (404)
/// bir sonrakine geçilir. API anahtarı repoya girmez ve adres yerine istek başlığında gönderilir.
/// </summary>
public class GeminiServisi : YapayZekaServisiTemeli
{
    private const string AnahtarYeriTutucu = "BURAYA_GEMINI_API_ANAHTARINI_YAPISTIRIN";
    private static readonly string[] VarsayilanModeller = { "gemini-3.5-flash-lite", "gemini-3.1-flash-lite", "gemini-flash-lite-latest" };
    private static readonly TimeSpan IstekSuresi = TimeSpan.FromSeconds(20);

    // HttpClient her istekte yeniden oluşturulmaz; tek nesne paylaşılır (önerilen kullanım).
    private static readonly HttpClient Http = new() { BaseAddress = new Uri("https://generativelanguage.googleapis.com/") };

    public override string Ad => "Gemini";

    public override async Task<HasarAnalizi> HasarAnalizEtAsync(HasarDosyasi hasar, Police police, CancellationToken iptal = default)
    {
        IConfiguration ayarlar = Ayarlar.Oku();
        string anahtar = ayarlar["Gemini:ApiKey"]?.Trim() ?? string.Empty;
        if (anahtar.Length == 0 || anahtar == AnahtarYeriTutucu)
            throw new YapayZekaException("Gemini API anahtarı girilmemiş (appsettings.json → Gemini:ApiKey).");

        string[] modeller = ayarlar.GetSection("Gemini:Modeller").GetChildren()
            .Select(m => m.Value).OfType<string>().Where(m => m.Length > 0).ToArray();
        if (modeller.Length == 0) modeller = VarsayilanModeller;

        string komut = KomutOlustur(hasar, police);
        var sorunlar = new List<string>();

        foreach (string model in modeller)
        {
            // Her model için en fazla 20 saniye beklenir; cevap gelmezse sıradakine geçilir.
            using var zamanAsimi = CancellationTokenSource.CreateLinkedTokenSource(iptal);
            zamanAsimi.CancelAfter(IstekSuresi);

            using var istek = new HttpRequestMessage(HttpMethod.Post, $"v1beta/models/{model}:generateContent")
            {
                Content = JsonContent.Create(IstekGovdesi(komut))
            };
            istek.Headers.Add("x-goog-api-key", anahtar);

            try
            {
                using HttpResponseMessage yanit = await Http.SendAsync(istek, zamanAsimi.Token);
                string govde = await yanit.Content.ReadAsStringAsync(zamanAsimi.Token);

                if (yanit.IsSuccessStatusCode)
                    return SonucuCoz(CevapMetni(govde), model);

                // Anahtar hatalıysa diğer modelleri denemenin anlamı yok.
                if (govde.Contains("API_KEY_INVALID") || yanit.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
                    throw new YapayZekaException("Gemini API anahtarı geçersiz veya yetkisiz. appsettings.json dosyasındaki anahtarı kontrol edin.");

                sorunlar.Add($"{model}: {DurumMetni(yanit.StatusCode)}");
            }
            catch (OperationCanceledException) when (!iptal.IsCancellationRequested)
            {
                sorunlar.Add($"{model}: 20 saniyede cevap vermedi");
            }
            catch (HttpRequestException)
            {
                // İnternet yoksa diğer Gemini modelleri de cevap veremez.
                throw new YapayZekaException("Gemini'ye ulaşılamadı (internet bağlantısı yok olabilir).");
            }
        }

        throw new YapayZekaException("Gemini modellerinin hiçbiri cevap veremedi: " + string.Join("; ", sorunlar) + ".");
    }

    /// <summary>Gemini'ye gönderilecek istek. Cevabın JSON şablonu (responseSchema) da burada verilir.</summary>
    private static object IstekGovdesi(string komut) => new
    {
        contents = new[] { new { parts = new[] { new { text = komut } } } },
        generationConfig = new
        {
            temperature = 0.2,
            responseMimeType = "application/json",
            responseSchema = new
            {
                type = "OBJECT",
                properties = new
                {
                    ozet = new { type = "STRING" },
                    risk = new { type = "STRING", @enum = new[] { "Dusuk", "Orta", "Yuksek" } }
                },
                required = new[] { "ozet", "risk" }
            }
        }
    };

    /// <summary>Gemini cevabının içinden modelin yazdığı metni çıkarır.</summary>
    private string CevapMetni(string govde)
    {
        try
        {
            using JsonDocument yanit = JsonDocument.Parse(govde);
            return yanit.RootElement.GetProperty("candidates")[0].GetProperty("content")
                .GetProperty("parts")[0].GetProperty("text").GetString() ?? string.Empty;
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or IndexOutOfRangeException or InvalidOperationException)
        {
            throw new YapayZekaException($"{Ad} cevabı anlaşılamadı.", ex);
        }
    }

    private static string DurumMetni(HttpStatusCode kod) => kod switch
    {
        HttpStatusCode.NotFound => "model bulunamadı veya kapatılmış",
        HttpStatusCode.TooManyRequests => "kullanım kotası doldu",
        HttpStatusCode.ServiceUnavailable => "yoğunluk var",
        _ => $"HTTP {(int)kod}"
    };
}
