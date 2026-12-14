namespace SigortaPro.Business.Exceptions;

/// <summary>
/// Kullanıcının girdiği bilgiler hatalı/eksik olduğunda fırlatılır.
/// Birden fazla hata varsa hepsi tek seferde listelenir.
/// </summary>
public class DogrulamaException : SigortaProException
{
    public IReadOnlyList<string> Hatalar { get; }

    public DogrulamaException(IEnumerable<string> hatalar)
        : this(hatalar.ToList())
    {
    }

    public DogrulamaException(string hata)
        : this(new List<string> { hata })
    {
    }

    private DogrulamaException(List<string> hatalar)
        : base(string.Join(Environment.NewLine, hatalar.Select(h => "• " + h)))
    {
        Hatalar = hatalar;
    }

    public override string Baslik => "Eksik veya hatalı bilgi";
}
