using SigortaPro.Business.Exceptions;
using SigortaPro.Entities;

namespace SigortaPro.Business.YapayZeka;

/// <summary>
/// Birden fazla yapay zeka servisini sırayla dener: ilki cevap veremezse ikincisine geçer.
/// Kendisi de IYapayZekaServisi olduğu için HasarServisi onu tek bir servis gibi kullanır
/// (çok biçimlilik). Sıra: önce Gemini (hızlı, internet), olmazsa yerel model (internetsiz).
/// </summary>
public class YedekliYapayZekaServisi : IYapayZekaServisi
{
    private readonly IReadOnlyList<IYapayZekaServisi> _servisler;

    public YedekliYapayZekaServisi(params IYapayZekaServisi[] servisler)
    {
        _servisler = servisler;
    }

    public string Ad => string.Join(" → ", _servisler.Select(s => s.Ad));

    public async Task<HasarAnalizi> HasarAnalizEtAsync(HasarDosyasi hasar, Police police, CancellationToken iptal = default)
    {
        var sorunlar = new List<string>();

        foreach (IYapayZekaServisi servis in _servisler)
        {
            try
            {
                return await servis.HasarAnalizEtAsync(hasar, police, iptal);
            }
            catch (YapayZekaException ex)
            {
                // Bu servis olmadı; sebebini not edip sıradakini dene.
                sorunlar.Add($"• {servis.Ad}: {ex.Message}");
            }
        }

        throw new YapayZekaException("Hiçbir yapay zeka servisi cevap veremedi:" + Environment.NewLine + string.Join(Environment.NewLine, sorunlar));
    }

    /// <summary>Tüm servisleri hazırlar; birinin hazırlanamaması (ör. Ollama kapalı) programı durdurmaz.</summary>
    public async Task HazirlaAsync(CancellationToken iptal = default)
    {
        foreach (IYapayZekaServisi servis in _servisler)
        {
            try { await servis.HazirlaAsync(iptal); }
            catch (YapayZekaException) { /* Analiz sırasında zaten anlamlı mesaj verilecek. */ }
        }
    }
}
