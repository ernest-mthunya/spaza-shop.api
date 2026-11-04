using System;
using System.Collections.Generic;
using System.Text;

namespace Spaza_Shop.Application.Users
{
    public record UserRegistrationRequest(
        string Email,
        string Password,
        string FirstName,
        string PhoneNumber,
        string LastName
    );

    public record UserRegistrationResponse(
        Guid Id,
        string Email
    );

    public record UserLoginRequest(
        string Email,
        string Password
    );

    public record AuthResponse(
        Guid Id,
        string Email,
        string Token
    );
}