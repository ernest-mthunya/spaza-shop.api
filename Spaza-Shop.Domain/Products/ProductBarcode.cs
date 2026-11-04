using System;
using System.Collections.Generic;
using System.Text;

namespace Spaza_Shop.Domain.Product
{
    /// <summary>
    /// Represents a barcode associated with a product.
    /// Barcodes allow products to be identified using a barcode scanner
    /// or manual barcode entry.
    /// </summary>
    public class ProductBarcode
    {
        /// <summary>
        /// Gets or sets the unique identifier of the barcode record.
        /// </summary>
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Gets or sets the barcode value used to identify the product.
        /// For example, a 13-digit EAN-13 barcode.
        /// </summary>
        public required string Barcode { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the product associated with this barcode.
        /// </summary>
        public Guid ProductId { get; set; }

        /// <summary>
        /// Gets or sets the product associated with this barcode.
        /// This navigation property allows Entity Framework Core to load
        /// the related product.
        /// </summary>
        public ProductEntity Product { get; set; } = null!;
    }
}
