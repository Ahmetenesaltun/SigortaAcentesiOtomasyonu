using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using SigortaPro.Business.Exceptions;
using SigortaPro.DataAccess;
using SigortaPro.Entities;

namespace SigortaPro.Business.YapayZeka;

/// <summary>
/// Bilgisayarda Ollama ile çalışan yerel modeli (varsayılan: Google'ın açık modeli Gemma) HttpClient ile çağırır.
/// İnternet gerekmez ve müşteri bilgisi bilgisayardan dışarı çıkmaz.
/// </summary>
public class OllamaServisi : YapayZekaServisiTemeli
{
    // Model ilk kez belleğe yüklenirken bir-iki dakika sürebilir, o yüzden süre uzun tutuldu.
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(180) };

    private readonly string _adres;
    private readonly string _model;

    public OllamaServisi()
    {
        IConfiguration ayarlar = Ayarlar.Oku();
        _adres = (ayarlar["Ollama:Adres"] is { Length: > 0 } a ? a : "http://localhost:11434").TrimEnd('/');
        _model = ayarlar["Ollama:Model"] is { Length: > 0 } m ? m : "gemma4:e4b";
    }

    public override string Ad => "Yerel model";

    public override async Task<HasarAnalizi> HasarAnalizEtAsync(HasarDosyasi hasar, Police police, CancellationToken iptal = default)
    {
        var govde = new
        {
            model = _model,
            prompt = KomutOlustur(hasar, police),
            stream = false,
            think = false,
            keep_alive = "60m", // Sunum boyunca model bellekte kalsın, her seferinde yeniden yüklenmesin
            options = new { temperature = 0.2 },
            // Cevabın JSON şablonu: Ollama modeli bu şablona uymaya zorlar.
            format = new
            {
                type = "object",
                properties = new
                {
                    ozet = new { type = "string" },
                    risk = new { type = "string", @enum = new[] { "Dusuk", "Orta", "Yuksek" } }
                },
                required = new[] { "ozet", "risk" }
            }
        };

        string cevap = await GonderAsync(govde, iptal);
        try
        {
            using JsonDocument belge = JsonDocument.Parse(cevap);
            return SonucuCoz(belge.RootElement.GetProperty("response").GetString() ?? string.Empty, _model);
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException)
        {
            throw new YapayZekaException($"{Ad} cevabı anlaşılamadı.", ex);
        }
    }

    /// <summary>Modeli boş bir istekle belleğe yükler; böylece ilk analiz de birkaç saniyede biter.</summary>
    public override async Task HazirlaAsync(CancellationToken iptal = default)
    {
        await GonderAsync(new { model = _model, prompt = "", keep_alive = "60m", stream = false }, iptal);
    }

    private async Task<string> GonderAsync(object govde, CancellationToken iptal)
    {
        try
        {
            using HttpResponseMessage yanit = await Http.PostAsJsonAsync($"{_adres}/api/generate", govde, iptal);
            string metin = await yanit.Content.ReadAsStringAsync(iptal);
            if (!yanit.IsSuccessStatusCode)
                throw new YapayZekaException(metin.Contains("not found")
                    ? $"Yerel model \"{_model}\" kurulu değil (komut: ollama pull {_model})."
                    : $"Yerel model hata verdi (HTTP {(int)yanit.StatusCode}).");
            return metin;
        }
        catch (HttpRequestException ex)
        {
            throw new YapayZekaException("Ollama çalışmıyor; yerel modele ulaşılamadı.", ex);
        }
        catch (TaskCanceledException ex) when (!iptal.IsCancellationRequested)
        {
            throw new YapayZekaException("Yerel model 3 dakika içinde cevap vermedi.", ex);
        }
    }
}
