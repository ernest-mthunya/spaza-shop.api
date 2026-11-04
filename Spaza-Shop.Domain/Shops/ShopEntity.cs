using Spaza_Shop.Domain.Product;
using System;
using System.Collections.Generic;
using System.Text;

namespace Spaza_Shop.Domain.Shops
{
    /// <summary>
    /// Represents a spaza shop registered on the SpazaStock platform.
    /// A shop owns its product registrations, inventory, sales and other
    /// shop-specific business records.
    /// </summary>
    public class ShopEntity
    {
        /// <summary>
        /// Gets or sets the unique identifier of the shop.
        /// Used to identify the shop and separate its business data.
        /// </summary>
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Gets or sets the registered or trading name of the shop.
        /// </summary>
        public required string Name { get; set; }

        /// <summary>
        /// Gets or sets the business registration number, if applicable.
        /// This field is optional because not all spaza shops are formally registered.
        /// </summary>
        public string? RegistrationNumber { get; set; }

        /// <summary>
        /// Gets or sets the shop's contact telephone number.
        /// Used for business communication and account-related notifications.
        /// </summary>
        public string? PhoneNumber { get; set; }

        /// <summary>
        /// Gets or sets the shop's contact email address.
        /// This field is optional.
        /// </summary>
        public string? Email { get; set; }

        /// <summary>
        /// Gets or sets the physical street address of the shop.
        /// </summary>
        public string? Address { get; set; }

        /// <summary>
        /// Gets or sets the city or town where the shop is located.
        /// </summary>
        public string? City { get; set; }

        /// <summary>
        /// Gets or sets the province where the shop is located.
        /// For example, Western Cape or Gauteng.
        /// </summary>
        public string? Province { get; set; }

        /// <summary>
        /// Gets or sets whether the shop is currently active on the platform.
        /// Inactive shops should not be allowed to process new transactions.
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Gets or sets the UTC date and time when the shop was registered.
        /// </summary>
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

        /// <summary>
        /// Gets or sets the products registered by this shop.
        /// Each entry contains shop-specific pricing and inventory settings.
        /// </summary>
        public ICollection<ShopProductEntity> ShopProducts { get; set; }
            = new List<ShopProductEntity>();
    }
}
