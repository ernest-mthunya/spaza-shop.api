using System;
using System.Collections.Generic;
using System.Text;

namespace Spaza_Shop.Application.Common
{
    public enum ErrorType
    {
        None = 0,
        Validation = 1,
        NotFound = 2,
        Conflict = 3,
        Failure = 4,
        Unauthorized = 5
    }

    public record Result<T>(
        bool IsSuccess,
        T? Value = default,
        ErrorType ErrorType = ErrorType.None,
        string? ErrorMessage = null)
    {
        public static Result<T> Success(T value) =>
            new(true, value, ErrorType.None, null);

        public static Result<T> Failure(string error) =>
            new(false, default, ErrorType.Failure, error);

        public static Result<T> Unauthorized(string error) =>
            new(false, default, ErrorType.Unauthorized, error);

        public static Result<T> BadRequest(string error) =>
            new(false, default, ErrorType.Validation, error);

        public static Result<T> NotFound(string error) =>
            new(false, default, ErrorType.NotFound, error);

        public static Result<T> Conflict(string error) =>
            new(false, default, ErrorType.Conflict, error);
    }
}
