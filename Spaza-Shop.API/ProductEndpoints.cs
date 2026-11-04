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

            group.MapPost("/", CreateProductAsync)
                .WithName("CreateProduct")
                .WithSummary("Add a new product to the shared global product list");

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

            return result.ToHttpResult(val => Results.Created($"/api/products/{val?.Id}", val));
        }

        private static async Task<IResult> CreateShopProductAsync(
            ShopProductRequest request,
            IProductService productService,
            CancellationToken cancellationToken)
        {
            var result = await productService.CreateShopProductAsync(request, cancellationToken);

            return result.ToHttpResult(val => Results.Created($"/api/products/shop/{val?.Id}", val));
        }
    }
}