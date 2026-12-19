using SigortaPro.Entities;

namespace SigortaPro.Business.YapayZeka;

/// <summary>
/// Hasar dosyasını analiz eden yapay zeka servisinin sözleşmesi (interface).
/// Üç sınıf bu sözleşmeyi uygular: GeminiServisi (internet), OllamaServisi (bilgisayardaki yerel model)
/// ve ikisini sırayla deneyen YedekliYapayZekaServisi. HasarServisi hangisiyle çalıştığını bilmez.
/// </summary>
public interface IYapayZekaServisi
{
    /// <summary>Servisin adı (hata mesajlarında ve sonuçta gösterilir).</summary>
    string Ad { get; }

    Task<HasarAnalizi> HasarAnalizEtAsync(HasarDosyasi hasar, Police police, CancellationToken iptal = default);

    /// <summary>İlk analizin hızlı olması için servisi önceden hazırlar (ör. yerel modeli belleğe yükler).</summary>
    Task HazirlaAsync(CancellationToken iptal = default);
}
