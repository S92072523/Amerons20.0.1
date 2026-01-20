using EcomBackend.Application.DTOs.Auth;
using EcomBackend.Application.Interfaces.Auth;
using EcomBackend.Application.Interfaces.Customers;
using EcomBackend.Domain.Entities.Customers;
using Google.Apis.Auth;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;
using System.Text.Json;

namespace EcomBackend.Infrastructure.Persistence.Auth
{
    /// <summary>
    /// Repository implementation for authentication operations.
    /// Handles Google OAuth token validation and JWT token generation.
    /// </summary>
    public class AuthRepository : IAuthRepository
    {
        private readonly IConfiguration _config;
        private readonly ICustomerAccountsRepository _customerRepo;

        public AuthRepository(IConfiguration config, ICustomerAccountsRepository customerRepo)
        {
            _config = config;
            _customerRepo = customerRepo;
        }

        /// <summary>
        /// Validates a Google ID token using Google's public keys and returns auth response.
        /// If the user doesn't exist, creates a new account.
        /// </summary>
        public async Task<AuthResponseDto?> AuthenticateGoogleAsync(string idToken)
        {
            try
            {
                // Get Google Client ID from configuration
                var googleClientId = _config["GoogleAuth:ClientId"];
                if (string.IsNullOrEmpty(googleClientId))
                {
                    throw new InvalidOperationException("Google Client ID is not configured.");
                }

                // Validate the Google ID token using Google's public keys
                // This verifies the token signature, expiration, and audience
                var settings = new GoogleJsonWebSignature.ValidationSettings
                {
                    Audience = new[] { googleClientId }
                };

                var payload = await GoogleJsonWebSignature.ValidateAsync(idToken, settings);

                // Extract user information from the validated token
                var email = payload.Email;
                var googleSubjectId = payload.Subject; // Unique Google user ID
                var firstName = payload.GivenName ?? string.Empty;
                var lastName = payload.FamilyName ?? string.Empty;

                // Check if user already exists in our database
                var existingAccount = await _customerRepo.GetByEmailAsync(email);

                CustomerAccount account;
                if (existingAccount == null)
                {
                    // Create new user account for first-time Google sign-in
                    var newAccount = new CustomerAccount
                    {
                        CustomerId = Guid.NewGuid(),
                        Email = email,
                        FirstName = firstName,
                        LastName = lastName,
                        GoogleSubjectId = googleSubjectId,
                        EmailVerified = true, // Google emails are verified
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        IsActive = true,
                        LastLoginAt = DateTime.UtcNow,
                        FailedLoginCount = 0
                    };
                    account = await _customerRepo.CreateAsync(newAccount);
                }
                else
                {
                    // Update existing account with Google info and last login
                    existingAccount.GoogleSubjectId = googleSubjectId;
                    existingAccount.EmailVerified = true;
                    existingAccount.LastLoginAt = DateTime.UtcNow;
                    existingAccount.FailedLoginCount = 0;
                    existingAccount.LockoutUntil = null;
                    account = await _customerRepo.UpdateAsync(existingAccount) ?? existingAccount;
                }

                // Generate and return JWT token
                return GenerateJwtToken(account.CustomerId, account.Email, account.FirstName, account.LastName);
            }
            catch (InvalidJwtException)
            {
                // Token validation failed (invalid signature, expired, wrong audience, etc.)
                return null;
            }
            catch (Exception)
            {
                // Log exception in production
                return null;
            }
        }

        /// <summary>
        /// Validates a Facebook access token using Facebook Graph API and returns auth response.
        /// If the user does not exist, a new account is created.
        /// </summary>
        public async Task<AuthResponseDto?> AuthenticateFacebookAsync(string accessToken)
        {
            try
            {
                var appId = _config["FacebookAuth:AppId"];
                var appSecret = _config["FacebookAuth:AppSecret"];

                if (string.IsNullOrWhiteSpace(appId) || string.IsNullOrWhiteSpace(appSecret))
                {
                    throw new InvalidOperationException("Facebook AppId/AppSecret are not configured.");
                }

                using var http = new HttpClient();

                // Step 1: Validate the access token belongs to our app and is valid.
                var appAccessToken = $"{appId}|{appSecret}";
                var debugUrl = $"https://graph.facebook.com/debug_token?input_token={accessToken}&access_token={appAccessToken}";
                var debugResponse = await http.GetAsync(debugUrl);
                if (!debugResponse.IsSuccessStatusCode) return null;

                using var debugJson = await JsonDocument.ParseAsync(await debugResponse.Content.ReadAsStreamAsync());
                var dataElement = debugJson.RootElement.GetProperty("data");
                var isValid = dataElement.GetProperty("is_valid").GetBoolean();
                var tokenAppId = dataElement.GetProperty("app_id").GetString();
                if (!isValid || !string.Equals(tokenAppId, appId, StringComparison.Ordinal)) return null;

                var facebookUserId = dataElement.GetProperty("user_id").GetString();
                if (string.IsNullOrWhiteSpace(facebookUserId)) return null;

                // Step 2: Fetch user profile for email/name.
                var profileUrl = $"https://graph.facebook.com/me?fields=id,email,first_name,last_name&access_token={accessToken}";
                var profileResponse = await http.GetAsync(profileUrl);
                if (!profileResponse.IsSuccessStatusCode) return null;

                using var profileJson = await JsonDocument.ParseAsync(await profileResponse.Content.ReadAsStreamAsync());
                var email = profileJson.RootElement.TryGetProperty("email", out var emailProp) ? emailProp.GetString() ?? string.Empty : string.Empty;
                var firstName = profileJson.RootElement.TryGetProperty("first_name", out var fnProp) ? fnProp.GetString() ?? string.Empty : string.Empty;
                var lastName = profileJson.RootElement.TryGetProperty("last_name", out var lnProp) ? lnProp.GetString() ?? string.Empty : string.Empty;

                if (string.IsNullOrWhiteSpace(email))
                {
                    // Without an email we cannot create/use the account reliably.
                    return null;
                }

                var existingAccount = await _customerRepo.GetByEmailAsync(email);

                CustomerAccount account;
                if (existingAccount == null)
                {
                    var newAccount = new CustomerAccount
                    {
                        CustomerId = Guid.NewGuid(),
                        Email = email,
                        FirstName = firstName,
                        LastName = lastName,
                        FacebookUserId = facebookUserId,
                        EmailVerified = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        IsActive = true,
                        LastLoginAt = DateTime.UtcNow,
                        FailedLoginCount = 0
                    };
                    account = await _customerRepo.CreateAsync(newAccount);
                }
                else
                {
                    existingAccount.FacebookUserId = facebookUserId;
                    existingAccount.EmailVerified = true;
                    existingAccount.LastLoginAt = DateTime.UtcNow;
                    existingAccount.FailedLoginCount = 0;
                    existingAccount.LockoutUntil = null;
                    account = await _customerRepo.UpdateAsync(existingAccount) ?? existingAccount;
                }

                return GenerateJwtToken(account.CustomerId, account.Email, account.FirstName, account.LastName);
            }
            catch (Exception)
            {
                // Log exception in production
                return null;
            }
        }

        /// <summary>
        /// Generates a JWT token for the authenticated user.
        /// Uses symmetric key signing with HMAC-SHA256.
        /// </summary>
        public AuthResponseDto GenerateJwtToken(Guid customerId, string email, string firstName, string lastName)
        {
            // Get JWT configuration from appsettings.json
            var jwtKey = _config["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key is not configured.");
            var jwtIssuer = _config["Jwt:Issuer"] ?? "EcomBackend";
            var jwtAudience = _config["Jwt:Audience"] ?? "EcomFrontend";
            var expirationMinutes = int.Parse(_config["Jwt:ExpirationMinutes"] ?? "60");

            // Create symmetric security key from the secret
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            // Define claims to include in the token
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, customerId.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, email),
                new Claim(JwtRegisteredClaimNames.GivenName, firstName),
                new Claim(JwtRegisteredClaimNames.FamilyName, lastName),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()), // Unique token ID
                new Claim(ClaimTypes.NameIdentifier, customerId.ToString())
            };

            var expiresAt = DateTime.UtcNow.AddMinutes(expirationMinutes);

            // Create the JWT token
            var token = new JwtSecurityToken(
                issuer: jwtIssuer,
                audience: jwtAudience,
                claims: claims,
                expires: expiresAt,
                signingCredentials: credentials
            );

            // Return the token and user info
            return new AuthResponseDto
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                ExpiresAt = expiresAt,
                CustomerId = customerId,
                Email = email,
                FirstName = firstName,
                LastName = lastName
            };
        }
    }
}
