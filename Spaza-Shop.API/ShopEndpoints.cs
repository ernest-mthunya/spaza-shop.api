using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Spaza_Shop.Application.Services;
using Spaza_Shop.Application.Shop;
using System.Threading;
using System.Threading.Tasks;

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

            return result.ToHttpResult(val => Results.Created($"/api/shops/{val?.Id}", val));
        }
    }
}