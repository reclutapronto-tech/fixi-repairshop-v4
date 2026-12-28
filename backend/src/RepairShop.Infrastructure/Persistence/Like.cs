using System.Globalization;
using System.Text;

namespace RepairShop.Infrastructure.Persistence;

internal static class Like
{
    /// <summary>"%term%" with LIKE wildcards escaped (PostgreSQL default escape char is backslash).</summary>
    public static string Contains(string term)
        => "%" + Escape(term.Trim()) + "%";

    /// <summary>
    /// Patrón sin acentos: "Maria" encuentra "María" y "María" encuentra "Maria".
    /// La columna se pasa por translate() en SQL (ver RepairShopDbContext.Unaccent).
    /// </summary>
    public static string ContainsUnaccented(string term)
        => "%" + Escape(Unaccent(term.Trim())) + "%";

    public static string Unaccent(string value)
    {
        var decomposed = value.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(decomposed.Length);
        foreach (var c in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
            sb.Append(c switch { 'ñ' => 'n', 'Ñ' => 'N', 'ç' => 'c', 'Ç' => 'C', _ => c });
        }
        return sb.ToString();
    }

    /// <summary>
    /// Patrón de dígitos con % entre cada uno: "811234" encuentra "+52 81 1234 5678"
    /// aunque el teléfono guardado traiga espacios, guiones o lada.
    /// </summary>
    public static string DigitsSequence(string digits)
        => "%" + string.Join("%", digits.ToCharArray()) + "%";

    public static string StartsWith(string term)
        => Escape(term.Trim()) + "%";

    private static string Escape(string value)
        => value.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
}
