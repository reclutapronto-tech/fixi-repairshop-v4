using System.Text.RegularExpressions;

namespace RepairShop.Api.Common;

/// <summary>
/// Rutas sin secretos para logs y errores: el token de seguimiento público y las firmas de
/// archivos no deben quedar en docker logs ni en el "instance" de un ProblemDetails.
/// </summary>
public static partial class PathRedaction
{
    [GeneratedRegex(@"(/public/orders/)[^/]+", RegexOptions.IgnoreCase)]
    private static partial Regex PublicToken();

    [GeneratedRegex(@"([?&](?:token|sig|signature|code)=)[^&]+", RegexOptions.IgnoreCase)]
    private static partial Regex QuerySecret();

    public static string Redact(string? path)
    {
        if (string.IsNullOrEmpty(path)) return path ?? "";
        var redacted = PublicToken().Replace(path, "$1***");
        return QuerySecret().Replace(redacted, "$1***");
    }
}
