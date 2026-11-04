using Spaza_Shop.Application.Common;
using Spaza_Shop.Application.Services;
using Spaza_Shop.Application.Shop;

namespace Spaza_Shop.API
{
    public static class ShopEndpoints
    {
        public static IEndpointRouteBuilder MapShopEndpoints(
            this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/shops")
                .WithTags("Shops");

            group.MapPost("/", CreateShopAsync)
                .WithName("CreateShop")
                .WithSummary("Register a new spaza shop");

            return app;
        }

        private static async Task<IResult> CreateShopAsync(
            ShopRequest request,
            IShopService shopService,
            CancellationToken cancellationToken)
        {
            var result = await shopService.CreateShopAsync(request, cancellationToken);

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

            return Results.Created($"/api/shops/{result.Value?.Id}", result.Value);
        }
    }
}
