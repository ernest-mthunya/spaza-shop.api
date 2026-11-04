using System;
using System.Collections.Generic;
using System.Text;

namespace Spaza_Shop.Application.Products
{
    /// <summary>
    /// Represents the data required to create a product for a shop.
    /// </summary>
    /// <param name="Name">Product name, for example Coca-Cola.</param>
    /// <param name="Brand">Product brand, if applicable.</param>
    /// <param name="Variant">Product variant, for example Original or Sugar Free.</param>
    /// <param name="PackageSize">Package size, for example 500 for a 500ml bottle.</param>
    /// <param name="PackageUnit">Package measurement unit, for example ml, g or kg.</param>
    /// <param name="BaseUnit">Inventory measurement unit, for example Each, Kg or Litre.</param>
    /// <param name="Barcode">Product barcode. Optional for products without barcodes.</param>
    /// <param name="CostPrice">Purchase price per base unit.</param>
    /// <param name="SellingPrice">Selling price per base unit.</param>
    /// <param name="ReorderLevel">Minimum stock quantity before a low-stock alert.</param>
    /// <param name="TrackExpiry">Indicates whether expiry dates should be tracked.</param>
    /// <param name="IsQuickProduct">Indicates whether the product appears in POS quick products.</param>
    public record ShopProductRequest(
       string Name,
       string? Brand,
       string? Variant,
       decimal? PackageSize,
       string? PackageUnit,
       string BaseUnit,
       string? Barcode,
       decimal CostPrice,
       decimal SellingPrice,
       decimal ReorderLevel,
       bool TrackExpiry,
       bool IsQuickProduct
    );

    public record ShopProductResponse(Guid Id);
}
