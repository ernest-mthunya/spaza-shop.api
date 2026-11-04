using Spaza_Shop.Application.Common;
using Spaza_Shop.Application.Shop;
using Spaza_Shop.Domain.Shops;
using System;
using System.Collections.Generic;
using System.Text;

namespace Spaza_Shop.Application.Services
{
    public interface IShopService
    {
        Task<Result<ShopCreatedResponse>> CreateShopAsync(
            ShopRequest request,
            CancellationToken cancellationToken);
    }

    public class ShopService : IShopService
    {
        public async Task<Result<ShopCreatedResponse>> CreateShopAsync(
            ShopRequest request,
            CancellationToken cancellationToken)
        {
            // Business validation rule
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return Result<ShopCreatedResponse>.BadRequest("Shop name is required.");
            }

            // Map request to the Domain ShopEntity
            var shopEntity = new ShopEntity
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                RegistrationNumber = request.RegistrationNumber,
               // PhoneNumber = request.PhoneNumber,
                //Email = request.Email,
                Address = request.Address,
                City = request.City,
                Province = request.Province
            };

            // Simulate database persistence (e.g., _context.Shops.Add(shopEntity); await _context.SaveChangesAsync();)
            await Task.CompletedTask;

            return Result<ShopCreatedResponse>.Success(new ShopCreatedResponse(shopEntity.Id));
        }
    }
 }
