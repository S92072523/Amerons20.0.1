using System;

namespace EcomBackend.Application.DTOs.Auth
{
    /// <summary>
    /// Request model for Facebook authentication.
    /// Contains the access token received from the Facebook JS SDK.
    /// </summary>
    public class FacebookTokenRequestDto
    {
        /// <summary>
        /// The Facebook access token from the frontend login flow.
        /// </summary>
        public string AccessToken { get; set; } = string.Empty;
    }
}
