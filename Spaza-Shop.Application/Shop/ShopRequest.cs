using System;
using System.Collections.Generic;
using System.Text;

namespace Spaza_Shop.Application.Shop
{
    /// <summary>
    /// Represents the data required to register a new spaza shop.
    /// </summary>
    public record ShopRequest(
        string Name,
        string? RegistrationNumber,
        string? PhoneNumber,
        string? Email,
        string? Address,
        string? City,
        string? Province
    );

    public record ShopCreatedResponse(Guid Id);
}
