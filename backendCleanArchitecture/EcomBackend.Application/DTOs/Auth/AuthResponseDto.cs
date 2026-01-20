using System;

namespace EcomBackend.Application.DTOs.Auth
{
    /// <summary>
    /// Response model returned after successful authentication.
    /// Contains the JWT token and user information.
    /// </summary>
    public class AuthResponseDto
    {
        /// <summary>
        /// The JWT access token to be used for authenticated API requests.
        /// </summary>
        public string Token { get; set; } = string.Empty;

        /// <summary>
        /// Token expiration time in UTC.
        /// </summary>
        public DateTime ExpiresAt { get; set; }

        /// <summary>
        /// User's unique identifier.
        /// </summary>
        public Guid CustomerId { get; set; }

        /// <summary>
        /// User's email address.
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// User's first name.
        /// </summary>
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// User's last name.
        /// </summary>
        public string LastName { get; set; } = string.Empty;
    }
}
