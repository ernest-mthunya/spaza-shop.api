using System;
using System.Collections.Generic;
using System.Text;

namespace Spaza_Shop.Application.Products
{
    /// <summary>
    /// Represents the data required to register a new product in the global catalogue.
    /// </summary>
    public record ProductRequest(
        string Name,
        string? Brand,
        string? Variant,
        decimal? PackageSize,
        string? PackageUnit,
        string? BaseUnit,
        IEnumerable<string>? Barcodes
    );

    public record ProductResponse(Guid Id);
}
