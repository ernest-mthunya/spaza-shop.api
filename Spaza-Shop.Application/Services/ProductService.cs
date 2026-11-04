using Spaza_Shop.Application.Common;
using Spaza_Shop.Application.Products;
using Spaza_Shop.Domain.Product;
using System;
using System.Collections.Generic;
using System.Text;

namespace Spaza_Shop.Application.Services
{
    public interface IProductService
    {
        Task<Result<ShopProductResponse>> CreateShopProductAsync(
            ShopProductRequest request,
            CancellationToken cancellationToken);

        Task<Result<ProductResponse>> CreateProductAsync(
            ProductRequest request,
            CancellationToken cancellationToken);
    }

    public class ProductService : IProductService
    {
        public async Task<Result<ProductResponse>> CreateProductAsync(
            ProductRequest request, 
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return Result<ProductResponse>.BadRequest("Product name is required.");
            }

            var productId = Guid.NewGuid();

            // Map request to your Domain ProductEntity
            var productEntity = new ProductEntity
            {
                Id = productId,
                Name = request.Name,
                Brand = request.Brand,
                Variant = request.Variant,
                PackageSize = request.PackageSize,
                PackageUnit = request.PackageUnit,
                BaseUnit = request.BaseUnit,
                Barcodes = request.Barcodes?
                    .Select(barcodeStr => new ProductBarcode
                    {
                        Id = Guid.NewGuid(),
                        Barcode = barcodeStr, // Correct property name from ProductBarcode class
                        ProductId = productId
                    })
                .ToList() ?? new List<ProductBarcode>()
            };

            // Simulate database persistence (e.g., _context.Products.Add(productEntity))
            await Task.CompletedTask;

            return Result<ProductResponse>.Success(new ProductResponse(productEntity.Id));
        }

        public async Task<Result<ShopProductResponse>> CreateShopProductAsync(
            ShopProductRequest request,
            CancellationToken cancellationToken)
        {
            if (request.SellingPrice < request.CostPrice)
            {
                return Result<ShopProductResponse>.BadRequest("Selling price cannot be less than cost price.");
            }

            var newProductId = Guid.NewGuid();
            await Task.CompletedTask;

            return Result<ShopProductResponse>.Success(new ShopProductResponse(newProductId));
        }
    }
}
