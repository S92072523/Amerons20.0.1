using EcomBackend.Application.DTOs.Auth;
using System;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Auth
{
    /// <summary>
    /// Interface for authentication operations.
    /// Handles Google OAuth validation and JWT token generation.
    /// </summary>
    public interface IAuthRepository
    {
        /// <summary>
        /// Validates a Google ID token and returns an authentication response with a JWT.
        /// Creates a new user account if one doesn't exist for the Google user.
        /// </summary>
        /// <param name="idToken">The Google ID token from the frontend.</param>
        /// <returns>Authentication response containing JWT and user info, or null if validation fails.</returns>
        Task<AuthResponseDto?> AuthenticateGoogleAsync(string idToken);

        /// <summary>
        /// Validates a Facebook access token and returns an authentication response with a JWT.
        /// Creates a new user account if one doesn't exist for the Facebook user.
        /// </summary>
        /// <param name="accessToken">The Facebook access token from the frontend.</param>
        /// <returns>Authentication response containing JWT and user info, or null if validation fails.</returns>
        Task<AuthResponseDto?> AuthenticateFacebookAsync(string accessToken);

        /// <summary>
        /// Generates a JWT token for an authenticated user.
        /// </summary>
        /// <param name="customerId">The user's unique identifier.</param>
        /// <param name="email">The user's email address.</param>
        /// <returns>Authentication response containing the JWT token.</returns>
        AuthResponseDto GenerateJwtToken(Guid customerId, string email, string firstName, string lastName);
    }
}
