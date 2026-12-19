using SigortaPro.Entities.Enums;

namespace SigortaPro.Business.YapayZeka;

/// <summary>
/// Yapay zekanın bir hasar dosyası için döndürdüğü sonuç (değiştirilemez record).
/// Kaynak: cevabı hangi modelin verdiği (ör. "Gemini · gemini-3.5-flash-lite").
/// </summary>
public sealed record HasarAnalizi(string Ozet, RiskSeviyesi Risk, string Kaynak);
