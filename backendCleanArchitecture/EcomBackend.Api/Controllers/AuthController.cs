using EcomBackend.Application.DTOs.Auth;
using EcomBackend.Application.Interfaces.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace EcomBackend.Api.Controllers
{
    /// <summary>
    /// Controller for authentication operations.
    /// Handles Google OAuth login and provides protected endpoint examples.
    /// </summary>
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthRepository _authRepo;

        public AuthController(IAuthRepository authRepo)
        {
            _authRepo = authRepo;
        }

        /// <summary>
        /// Authenticates a user using a Google ID token.
        /// Validates the token using Google's public keys and returns a JWT for API access.
        /// </summary>
        /// <param name="request">The Google token request containing the ID token.</param>
        /// <returns>JWT token and user info on success, 401 Unauthorized on failure.</returns>
        /// <remarks>
        /// POST /api/auth/google
        /// Body: { "idToken": "eyJhbGciOiJSUzI1NiIsInR5cCI6..." }
        /// 
        /// The ID token is obtained from Google Identity Services on the frontend.
        /// </remarks>
        [HttpPost("google")]
        [AllowAnonymous]
        public async Task<ActionResult<AuthResponseDto>> GoogleLogin([FromBody] GoogleTokenRequestDto request)
        {
            // Validate request
            if (string.IsNullOrWhiteSpace(request?.IdToken))
            {
                return BadRequest(new { message = "Google ID token is required." });
            }

            // Validate Google token and authenticate user
            var authResponse = await _authRepo.AuthenticateGoogleAsync(request.IdToken);

            if (authResponse == null)
            {
                return Unauthorized(new { message = "Invalid Google token." });
            }

            return Ok(authResponse);
        }

        /// <summary>
        /// Authenticates a user using a Facebook access token.
        /// Validates the token against Facebook Graph API and returns a JWT for API access.
        /// </summary>
        /// <param name="request">The Facebook token request containing the access token.</param>
        /// <returns>JWT token and user info on success, 401 Unauthorized on failure.</returns>
        /// <remarks>
        /// POST /api/auth/facebook
        /// Body: { "accessToken": "EAABsb..." }
        /// </remarks>
        [HttpPost("facebook")]
        [AllowAnonymous]
        public async Task<ActionResult<AuthResponseDto>> FacebookLogin([FromBody] FacebookTokenRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(request?.AccessToken))
            {
                return BadRequest(new { message = "Facebook access token is required." });
            }

            var authResponse = await _authRepo.AuthenticateFacebookAsync(request.AccessToken);

            if (authResponse == null)
            {
                return Unauthorized(new { message = "Invalid Facebook token." });
            }

            return Ok(authResponse);
        }

        /// <summary>
        /// Example protected endpoint that requires authentication.
        /// Returns the current user's profile information from the JWT claims.
        /// </summary>
        /// <returns>User profile information.</returns>
        /// <remarks>
        /// GET /api/auth/me
        /// Headers: Authorization: Bearer {jwt_token}
        /// </remarks>
        [HttpGet("me")]
        [Authorize]
        public ActionResult GetCurrentUser()
        {
            // Extract user information from JWT claims
            var customerId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var firstName = User.FindFirst(ClaimTypes.GivenName)?.Value;
            var lastName = User.FindFirst(ClaimTypes.Surname)?.Value;

            return Ok(new
            {
                customerId,
                email,
                firstName,
                lastName,
                message = "You are authenticated!"
            });
        }

        /// <summary>
        /// Example protected endpoint demonstrating authorization.
        /// This shows how to use the JWT token to protect API endpoints.
        /// </summary>
        /// <returns>Protected data.</returns>
        /// <remarks>
        /// GET /api/auth/protected
        /// Headers: Authorization: Bearer {jwt_token}
        /// </remarks>
        [HttpGet("protected")]
        [Authorize]
        public ActionResult GetProtectedData()
        {
            return Ok(new
            {
                message = "This is protected data accessible only with a valid JWT token.",
                timestamp = System.DateTime.UtcNow,
                userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            });
        }
    }
}
