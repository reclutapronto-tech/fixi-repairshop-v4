using RepairShop.Application.Common;

namespace RepairShop.Api.Common;

public static class HttpExtensions
{
    public const string TotalCountHeader = "X-Total-Count";

    public static string? ClientIp(this HttpContext http) => http.Connection.RemoteIpAddress?.ToString();

    public static string? UserAgent(this HttpContext http)
    {
        var ua = http.Request.Headers.UserAgent.ToString();
        return string.IsNullOrWhiteSpace(ua) ? null : ua.Length > 300 ? ua[..300] : ua;
    }

    /// <summary>
    /// Content-Disposition seguro: un nombre con acento (cotización-...) crudo en el encabezado
    /// hacía que Kestrel rechazara la respuesta con 500. Se manda filename ASCII + filename* UTF-8.
    /// </summary>
    public static string SafeContentDisposition(string? fileName, string disposition = "inline")
    {
        var name = string.IsNullOrWhiteSpace(fileName) ? "documento.pdf" : fileName.Trim();
        var ascii = new string(name.Normalize(System.Text.NormalizationForm.FormD)
            .Where(c => System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.NonSpacingMark)
            .Select(c => c is >= ' ' and <= '~' && c != '"' && c != '\\' ? c : '-')
            .ToArray());
        if (string.IsNullOrWhiteSpace(ascii)) ascii = "documento.pdf";
        return $"{disposition}; filename=\"{ascii}\"; filename*=UTF-8''{Uri.EscapeDataString(name)}";
    }

    public static IReadOnlyList<T> WithTotal<T>(this HttpResponse response, PagedResult<T> page)
    {
        response.Headers[TotalCountHeader] = page.Total.ToString();
        return page.Items;
    }
}
