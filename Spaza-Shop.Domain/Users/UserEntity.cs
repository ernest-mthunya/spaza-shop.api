using Spaza_Shop.Domain.Shops;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace Spaza_Shop.Domain.Users
{
    /// <summary>
    /// Represents a registered user on the platform who can own and manage spaza shops.
    /// </summary>
    public class UserEntity
    {
        /// <summary>
        /// Gets or sets the unique identifier of the user.
        /// </summary>
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Gets or sets the user's email address (used for login and communication).
        /// </summary>

        public required string Email { get; set; }


        /// <summary>
        /// Gets or sets the user's phone number.
        /// </summary>
        public required string PhoneNumber { get; set; }

        /// <summary>
        /// Gets or sets the securely hashed password.
        /// </summary>
        public required string PasswordHash { get; set; }

        /// <summary>
        /// Gets or sets the user's first name.
        /// </summary>
        public required string FirstName { get; set; }

        /// <summary>
        /// Gets or sets the user's last name.
        /// </summary>
        public required string LastName { get; set; }

        /// <summary>
        /// Gets or sets whether the user account is active.
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Gets or sets the UTC date and time when the user registered.
        /// </summary>
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

        /// <summary>
        /// Gets or sets the shops owned by this user.
        /// </summary>
        public ICollection<ShopEntity> Shops { get; set; } = new List<ShopEntity>();
    }
}
