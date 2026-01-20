using System;

namespace EcomBackend.Application.DTOs.Auth
{
    /// <summary>
    /// Request model for Google authentication.
    /// Contains the ID token received from Google Identity Services on the frontend.
    /// </summary>
    public class GoogleTokenRequestDto
    {
        /// <summary>
        /// The Google ID token (credential) from the frontend Google Sign-In.
        /// </summary>
        public string IdToken { get; set; } = string.Empty;
    }
}
