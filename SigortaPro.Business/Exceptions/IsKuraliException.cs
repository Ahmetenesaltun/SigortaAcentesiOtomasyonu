namespace SigortaPro.Business.Exceptions;

/// <summary>
/// Bilgiler doğru olsa bile işlem iş kurallarına aykırıysa fırlatılır.
/// Örnek: poliçesi olan aracı silmek, ödenmiş taksiti tekrar ödemek, hatalı şifre.
/// </summary>
public class IsKuraliException : SigortaProException
{
    public IsKuraliException(string mesaj, Exception? icHata = null)
        : base(mesaj, icHata)
    {
    }

    public override string Baslik => "İşlem yapılamadı";
}
