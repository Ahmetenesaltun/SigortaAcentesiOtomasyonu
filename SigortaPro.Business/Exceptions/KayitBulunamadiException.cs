namespace SigortaPro.Business.Exceptions;

/// <summary>İstenen kayıt veritabanında yoksa fırlatılır.</summary>
public class KayitBulunamadiException : SigortaProException
{
    public KayitBulunamadiException(string kayitTuru, int id)
        : base($"{id} numaralı {kayitTuru} kaydı bulunamadı. Kayıt silinmiş olabilir.")
    {
    }

    public override string Baslik => "Kayıt bulunamadı";
}
