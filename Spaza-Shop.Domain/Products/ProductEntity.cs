namespace Spaza_Shop.Domain.Product
{
    /// <summary>
    /// Represents a product in the shared product catalogue.
    /// A product can be linked to multiple shops, each with its own pricing and stock.
    /// </summary>
    public class ProductEntity
    {
        /// <summary>
        /// Gets or sets the unique identifier of the product.
        /// </summary>
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Gets or sets the product name, for example Coca-Cola.
        /// </summary>
        public required string Name { get; set; }

        /// <summary>
        /// Gets or sets the product brand, for example Coca-Cola, Simba or Nestlé.
        /// This property is optional when the product does not have a known brand.
        /// </summary>
        public string? Brand { get; set; }

        /// <summary>
        /// Gets or sets the product variant, for example Original, Sugar Free or Salted.
        /// This helps distinguish products belonging to the same brand.
        /// </summary>
        public string? Variant { get; set; }

        /// <summary>
        /// Gets or sets the package size, for example 500 for a 500ml bottle.
        /// The unit of measurement is specified by PackageUnit.
        /// </summary>
        public decimal? PackageSize { get; set; }

        /// <summary>
        /// Gets or sets the package measurement unit, for example ml, g, kg or L.
        /// </summary>
        public string? PackageUnit { get; set; }

        /// <summary>
        /// Gets or sets the base unit used to measure inventory.
        /// Examples include Each, Kg, Litre and Pack.
        /// </summary>
        public string? BaseUnit { get; set; }

        /// <summary>
        /// Gets or sets whether the product is available for selection
        /// in the global product catalogue.
        /// Inactive products are retained for historical records.
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Gets or sets the UTC date and time when the product was created.
        /// </summary>
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

        /// <summary>
        /// Gets or sets the barcodes associated with this product.
        /// A product can have multiple barcodes, provided each barcode
        /// uniquely identifies this product.
        /// </summary>
        public ICollection<ProductBarcode> Barcodes { get; set; }
            = new List<ProductBarcode>();
    }
}
