using Spaza_Shop.Domain.Shops;
using System;
using System.Collections.Generic;
using System.Text;

namespace Spaza_Shop.Domain.Product
{
    /// <summary>
    /// Represents a product registered by a specific shop.
    /// Stores shop-specific pricing, inventory settings and product availability.
    /// The same global product can be registered by multiple shops.
    /// </summary>
    public class ShopProductEntity
    {
        /// <summary>
        /// Gets or sets the unique identifier of the shop product record.
        /// </summary>
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Gets or sets the identifier of the shop that owns this product registration.
        /// Used to separate product information between shops.
        /// </summary>
        public Guid ShopId { get; set; }

        public ShopEntity Shop { get; set; } = null!;

        /// <summary>
        /// Gets or sets the identifier of the global catalogue product.
        /// </summary>
        public Guid ProductId { get; set; }

        /// <summary>
        /// Gets or sets the global product associated with this shop product.
        /// </summary>
        public ProductEntity Product { get; set; } = null!;

        /// <summary>
        /// Gets or sets the price the shop pays to purchase one base unit
        /// of the product from its supplier.
        /// Used for calculating stock value and estimated profit.
        /// </summary>
        public decimal CostPrice { get; set; }

        /// <summary>
        /// Gets or sets the price at which the shop sells one base unit
        /// of the product to customers.
        /// </summary>
        public decimal SellingPrice { get; set; }

        /// <summary>
        /// Gets or sets the minimum stock quantity at which the shop
        /// should receive a low-stock notification.
        /// </summary>
        public decimal ReorderLevel { get; set; }

        /// <summary>
        /// Gets or sets whether expiry dates should be tracked for this product
        /// when stock is received into the shop.
        /// </summary>
        public bool TrackExpiry { get; set; }

        /// <summary>
        /// Gets or sets whether this product should appear in the POS quick-product
        /// section for items that do not have barcodes or are frequently sold.
        /// </summary>
        public bool IsQuickProduct { get; set; }

        /// <summary>
        /// Gets or sets whether the product is currently available for sale
        /// in this shop.
        /// Setting this to false does not delete its historical sales or stock records.
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Gets or sets the UTC date and time when the product was registered
        /// by the shop.
        /// </summary>
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    }
}