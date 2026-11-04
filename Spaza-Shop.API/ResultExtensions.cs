using Spaza_Shop.Application.Common;

namespace Spaza_Shop.API
{
    public static class ResultExtensions
    {
        public static IResult ToHttpResult<T>(this Result<T> r, Func<T, IResult> onSuccess) =>
            r.IsSuccess ? onSuccess(r.Value!) : r.ErrorType switch
            {
                ErrorType.Validation => Results.Problem(r.ErrorMessage, statusCode: 400),
                ErrorType.Unauthorized => Results.Problem(r.ErrorMessage, statusCode: 401),
                ErrorType.NotFound => Results.Problem(r.ErrorMessage, statusCode: 404),
                ErrorType.Conflict => Results.Problem(r.ErrorMessage, statusCode: 409),
                ErrorType.Failure => Results.Problem(r.ErrorMessage, statusCode: 500),
                _ => Results.Problem(statusCode: 500)
            };
    }
}
