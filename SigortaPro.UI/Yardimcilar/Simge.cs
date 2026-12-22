namespace SigortaPro.UI.Yardimcilar;

/// <summary>
/// Uygulamanın simgesi (lacivert kalkan + onay işareti). sigortapro.ico programın içine gömülüdür;
/// pencerelerin başlık çubuğunda ve görev çubuğunda bu simge görünür.
/// </summary>
internal static class Simge
{
    private static Icon? _uygulama;

    /// <summary>Simgeyi ilk istendiğinde bir kez yükler, sonra aynı nesneyi döndürür.</summary>
    public static Icon Uygulama => _uygulama ??= new Icon(
        typeof(Simge).Assembly.GetManifestResourceStream("SigortaPro.UI.sigortapro.ico")
        ?? throw new InvalidOperationException("sigortapro.ico programa gömülmemiş."));
}
