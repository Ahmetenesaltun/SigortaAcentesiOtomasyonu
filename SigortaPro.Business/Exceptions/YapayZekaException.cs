namespace SigortaPro.Business.Exceptions;

/// <summary>
/// Yapay zeka (Gemini) analizi yapılamadığında fırlatılır.
/// Örnek: API anahtarı girilmemiş, internet yok, kota dolmuş, yanıt anlaşılamadı.
/// </summary>
public class YapayZekaException : SigortaProException
{
    public YapayZekaException(string mesaj, Exception? icHata = null)
        : base(mesaj, icHata)
    {
    }

    public override string Baslik => "Yapay zeka analizi yapılamadı";
}
