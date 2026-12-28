namespace RepairShop.Domain.Common;

public static class Money
{
    /// <summary>Techo razonable para un monto individual (pago, precio, movimiento): evita dedazos que contaminan caja/reportes.</summary>
    public const decimal MaxAmount = 10_000_000m;
    /// <summary>Techo para el total de una cotización/venta.</summary>
    public const decimal MaxTotal = 50_000_000m;
    public const decimal MaxQuantity = 10_000m;

    // Monedas reales que un taller de la región puede usar. Una inventada (XXX, ABC) rompe formatos y reportes.
    private static readonly HashSet<string> KnownCurrencies = new(StringComparer.Ordinal)
    {
        "MXN", "USD", "EUR", "ARS", "BRL", "CLP", "COP", "PEN", "UYU", "PYG", "BOB",
        "GTQ", "DOP", "CRC", "PAB", "HNL", "NIO", "CUP", "GBP", "CAD", "AUD", "JPY", "CNY"
    };

    public static bool IsKnownCurrency(string? currency)
        => currency is not null && KnownCurrencies.Contains(currency.Trim().ToUpperInvariant());

    public static decimal Round(decimal amount)
        => decimal.Round(amount, 2, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Normalizes an ISO-4217 currency code (e.g. "mxn" -> "MXN") and rejects invented codes.
    /// </summary>
    public static string NormalizeCurrency(string? currency)
    {
        var c = (currency ?? "").Trim().ToUpperInvariant();
        if (!KnownCurrencies.Contains(c))
            throw new DomainException("La moneda no es válida. Usa un código real de 3 letras (ej: MXN, USD).");
        return c;
    }

    public static void EnsureAmount(decimal amount, string label = "El monto")
    {
        if (amount > MaxAmount)
            throw new DomainException($"{label} supera el máximo permitido ({MaxAmount:#,0}). Revisa si fue un dedazo.");
    }
}
