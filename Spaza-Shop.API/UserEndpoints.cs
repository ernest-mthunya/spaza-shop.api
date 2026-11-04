using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Spaza_Shop.Application.Services;
using Spaza_Shop.Application.Users;

namespace Spaza_Shop.API
{
    public static class UserEndpoints
    {
        public static IEndpointRouteBuilder MapUserEndpoints(
            this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/users")
                .WithTags("Users");

            group.MapPost("/register", RegisterUserAsync)
                .WithName("RegisterUser")
                .WithSummary("Register a new user account");

            group.MapPost("/login", LoginUserAsync)
                .WithName("LoginUser")
                .WithSummary("Authenticate a user and return a JWT token");

            return app;
        }

        private static async Task<IResult> RegisterUserAsync(
            UserRegistrationRequest request,
            IUserService userService,
            CancellationToken cancellationToken)
        {
            var result = await userService.RegisterUserAsync(request, cancellationToken);

            return result.ToHttpResult(val => Results.Created($"/api/users/{val?.Id}", val));
        }

        private static async Task<IResult> LoginUserAsync(
            UserLoginRequest request,
            IUserService userService,
            CancellationToken cancellationToken)
        {
            var result = await userService.LoginAsync(request, cancellationToken);

            return result.ToHttpResult(val => Results.Ok(val));
        }
    }
}