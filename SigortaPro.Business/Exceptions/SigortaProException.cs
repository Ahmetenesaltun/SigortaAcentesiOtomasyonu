namespace SigortaPro.Business.Exceptions;

/// <summary>
/// Uygulamadaki tüm özel hataların soyut temel sınıfı.
/// UI katmanı "catch (SigortaProException)" ile hepsini tek yerde yakalayabilir.
/// </summary>
public abstract class SigortaProException : Exception
{
    protected SigortaProException(string mesaj, Exception? icHata = null)
        : base(mesaj, icHata)
    {
    }

    /// <summary>Mesaj kutusunun başlığında gösterilecek metin.</summary>
    public abstract string Baslik { get; }
}
