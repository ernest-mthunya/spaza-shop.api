using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Spaza_Shop.Application.Common;
using Spaza_Shop.Application.Products;
using Spaza_Shop.Application.Services;

namespace Spaza_Shop.API
{
    public static class ProductEndpoints
    {
        public static IEndpointRouteBuilder MapProductEndpoints(
            this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/products")
                .WithTags("Products");

            // Global shared product endpoint
            group.MapPost("/", CreateProductAsync)
                .WithName("CreateProduct")
                .WithSummary("Add a new product to the shared global product list");

            // Shop-specific product endpoint
            group.MapPost("/shop", CreateShopProductAsync)
                .WithName("CreateShopProduct")
                .WithSummary("Register a product for a specific shop");

            return app;
        }

        private static async Task<IResult> CreateProductAsync(
            ProductRequest request,
            IProductService productService,
            CancellationToken cancellationToken)
        {
            var result = await productService.CreateProductAsync(request, cancellationToken);

            if (!result.IsSuccess)
            {
                return result.ErrorType switch
                {
                    ErrorType.Validation => Results.BadRequest(new { error = result.ErrorMessage }),
                    ErrorType.NotFound => Results.NotFound(new { error = result.ErrorMessage }),
                    ErrorType.Conflict => Results.Conflict(new { error = result.ErrorMessage }),
                    _ => Results.StatusCode(500)
                };
            }

            return Results.Created($"/api/products/{result.Value?.Id}", result.Value);
        }

        private static async Task<IResult> CreateShopProductAsync(
            ShopProductRequest request,
            IProductService productService,
            CancellationToken cancellationToken)
        {
            var result = await productService.CreateShopProductAsync(
                request,
                cancellationToken);

            if (!result.IsSuccess)
            {
                return result.ErrorType switch
                {
                    ErrorType.Validation => Results.BadRequest(new { error = result.ErrorMessage }),
                    ErrorType.NotFound => Results.NotFound(new { error = result.ErrorMessage }),
                    ErrorType.Conflict => Results.Conflict(new { error = result.ErrorMessage }),
                    _ => Results.StatusCode(500)
                };
            }

            return Results.Created($"/api/products/shop/{result.Value?.Id}", result.Value);
        }
    }
}