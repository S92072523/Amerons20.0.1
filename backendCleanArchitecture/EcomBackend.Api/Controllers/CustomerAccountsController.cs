using AutoMapper;
using EcomBackend.Application.DTOs.Customers;
using EcomBackend.Application.Interfaces.Customers;
using EcomBackend.Application.Interfaces.Auth;
using EcomBackend.Domain.Entities.Customers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Mail;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/customer-accounts")]
    public class CustomerAccountsController : ControllerBase
    {
        private readonly ICustomerAccountsRepository _repo;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IAuthRepository _authRepo;

        public CustomerAccountsController(ICustomerAccountsRepository repo, IMapper mapper, IConfiguration config, IAuthRepository authRepo)
        {
            _repo = repo;
            _mapper = mapper;
            _config = config;
            _authRepo = authRepo;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<CustomerAccountDto>>(items);

            var columns = new[]
            {
                new { key = "customerId", label = "Customer ID" },
                new { key = "email", label = "Email" },
                new { key = "phoneE164", label = "Phone" },
                new { key = "firstName", label = "First Name" },
                new { key = "lastName", label = "Last Name" },
                new { key = "defaultAddressId", label = "Default Address ID" },
                new { key = "defaultAddress", label = "Default Address" },
                new { key = "loyaltyTier", label = "Loyalty Tier" },
                new { key = "points", label = "Points" },
                new { key = "marketingOptIn", label = "Marketing Opt-In" },
                new { key = "isBusiness", label = "Is Business" },
                new { key = "businessName", label = "Business Name" },
                new { key = "taxRegistrationNumber", label = "Tax Registration Number" },
                new { key = "createdAt", label = "Created" },
                new { key = "updatedAt", label = "Updated" },
                new { key = "isActive", label = "Active" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetById(Guid id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return NotFound();
            return Ok(_mapper.Map<CustomerAccountDto>(entity));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] CustomerAccountDto dto)
        {
            var entity = _mapper.Map<CustomerAccount>(dto);
            entity.CustomerId = Guid.NewGuid();
            entity.CreatedAt = DateTime.UtcNow;
            entity.UpdatedAt = DateTime.UtcNow;
            // Accept password via header or JSON body (fallback) without changing DTO shape
            string plainPassword = HttpContext.Request.Headers["X-PlainPassword"].ToString();
            if (string.IsNullOrWhiteSpace(plainPassword))
            {
                try
                {
                    using var reader = new System.IO.StreamReader(HttpContext.Request.Body);
                    var raw = await reader.ReadToEndAsync();
                    if (!string.IsNullOrWhiteSpace(raw))
                    {
                        using var doc = System.Text.Json.JsonDocument.Parse(raw);
                        if (doc.RootElement.TryGetProperty("password", out var pwProp) && pwProp.ValueKind == System.Text.Json.JsonValueKind.String)
                        {
                            plainPassword = pwProp.GetString();
                        }
                    }
                    // Reset body stream position so model binding isn't affected in other scenarios
                    if (HttpContext.Request.Body.CanSeek)
                        HttpContext.Request.Body.Position = 0;
                }
                catch { /* ignore parse errors */ }
            }

            if (!string.IsNullOrWhiteSpace(plainPassword))
            {
                using var rng = System.Security.Cryptography.RandomNumberGenerator.Create();
                var salt = new byte[16];
                rng.GetBytes(salt);
                var iter = 100_000;
                using var pbkdf2 = new System.Security.Cryptography.Rfc2898DeriveBytes(plainPassword, salt, iter, System.Security.Cryptography.HashAlgorithmName.SHA256);
                var hash = pbkdf2.GetBytes(32);
                entity.PasswordSalt = salt;
                entity.PasswordHash = hash;
                entity.PasswordHashAlgorithm = "PBKDF2-SHA256";
                entity.EmailVerified = false;
                entity.FailedLoginCount = 0;
            }
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.CustomerId }, _mapper.Map<CustomerAccountDto>(created));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] CustomerAccountDto dto)
        {
            var entity = _mapper.Map<CustomerAccount>(dto);
            entity.CustomerId = id;
            var updated = await _repo.UpdateAsync(entity);
            if (updated == null) return NotFound();
            return Ok(_mapper.Map<CustomerAccountDto>(updated));
        }

        [HttpPost("sign-in")]
        public async Task<ActionResult> SignIn([FromBody] JsonElement body)
        {
            string email = body.TryGetProperty("email", out var emailProp) ? emailProp.GetString() : null;
            string password = body.TryGetProperty("password", out var pwProp) ? pwProp.GetString() : null;
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password)) return BadRequest(new { message = "Email and password are required." });

            var acct = await _repo.GetByEmailAsync(email);
            if (acct == null) return Unauthorized(new { message = "Invalid credentials." });

            if (acct.LockoutUntil.HasValue && acct.LockoutUntil.Value > DateTime.UtcNow)
                return Unauthorized(new { message = "Account locked. Try later." });

            if (acct.PasswordSalt == null || acct.PasswordHash == null) return Unauthorized(new { message = "Invalid credentials." });
            using var pbkdf2 = new System.Security.Cryptography.Rfc2898DeriveBytes(password, acct.PasswordSalt, 100_000, System.Security.Cryptography.HashAlgorithmName.SHA256);
            var computed = pbkdf2.GetBytes(32);
            var ok = System.Linq.Enumerable.SequenceEqual(computed, acct.PasswordHash);
            if (!ok)
            {
                acct.FailedLoginCount += 1;
                if (acct.FailedLoginCount >= 5)
                {
                    acct.LockoutUntil = DateTime.UtcNow.AddMinutes(15);
                }
                await _repo.UpdateAsync(acct);
                return Unauthorized(new { message = "Invalid credentials." });
            }

            acct.FailedLoginCount = 0;
            acct.LastLoginAt = DateTime.UtcNow;
            var updated = await _repo.UpdateAsync(acct);

            // Generate JWT token for the authenticated user
            var authResponse = _authRepo.GenerateJwtToken(
                updated.CustomerId,
                updated.Email,
                updated.FirstName,
                updated.LastName
            );

            return Ok(authResponse);
        }

        [HttpPost("forgot-password")]
        public async Task<ActionResult> ForgotPassword([FromBody] JsonElement body)
        {
            var email = body.TryGetProperty("email", out var emailProp) ? emailProp.GetString() : null;
            if (string.IsNullOrWhiteSpace(email)) return BadRequest(new { message = "Email is required." });

            var acct = await _repo.GetByEmailAsync(email);
            if (acct == null)
            {
                // Do not reveal whether the account exists
                return Ok(new { message = "If an account exists for this email, a reset email has been sent." });
            }

            // Generate a temporary password and set it
            var tempPassword = GenerateTemporaryPassword();
            using var rng = System.Security.Cryptography.RandomNumberGenerator.Create();
            var salt = new byte[16];
            rng.GetBytes(salt);
            var iter = 100_000;
            using var pbkdf2 = new System.Security.Cryptography.Rfc2898DeriveBytes(tempPassword, salt, iter, System.Security.Cryptography.HashAlgorithmName.SHA256);
            var hash = pbkdf2.GetBytes(32);
            acct.PasswordSalt = salt;
            acct.PasswordHash = hash;
            acct.PasswordHashAlgorithm = "PBKDF2-SHA256";
            acct.FailedLoginCount = 0;
            acct.LockoutUntil = null;
            acct.UpdatedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(acct);

            // Send the temporary password via email. Fail silently to avoid leaking info.
            try
            {
                await SendResetEmailAsync(email, tempPassword);
            }
            catch
            {
                // Ignore sending errors to avoid user enumeration and not expose infra details
            }

            return Ok(new { message = "If an account exists for this email, a reset email has been sent." });
        }

        private string GenerateTemporaryPassword()
        {
            const string chars = "ABCDEFGHJKMNPQRSTUVWXYZabcdefghjkmnpqrstuvwxyz23456789@$!%*?";
            Span<byte> buffer = stackalloc byte[16];
            var passwordChars = new char[12];
            using var rng = System.Security.Cryptography.RandomNumberGenerator.Create();
            for (int i = 0; i < passwordChars.Length; i++)
            {
                rng.GetBytes(buffer); // fill
                passwordChars[i] = chars[buffer[0] % chars.Length];
            }
            return new string(passwordChars);
        }

        private async Task SendResetEmailAsync(string toEmail, string tempPassword)
        {
            var host = _config["Smtp:Host"];
            var port = int.TryParse(_config["Smtp:Port"], out var p) ? p : 587;
            var user = _config["Smtp:Username"];
            var pass = _config["Smtp:Password"];
            var from = _config["Smtp:FromEmail"] ?? user;
            var enableSsl = bool.TryParse(_config["Smtp:EnableSsl"], out var ssl) ? ssl : true;

            if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(from))
            {
                throw new InvalidOperationException("SMTP settings are missing.");
            }

            using var client = new SmtpClient(host, port)
            {
                EnableSsl = enableSsl,
                Credentials = string.IsNullOrWhiteSpace(user) ? CredentialCache.DefaultNetworkCredentials : new NetworkCredential(user, pass)
            };

            using var mail = new MailMessage(from, toEmail)
            {
                Subject = "Your Amerons password reset",
                Body = $"We generated a temporary password for your account.\n\nTemporary password: {tempPassword}\n\nSign in and update your password from your account settings.",
                IsBodyHtml = false
            };

            await client.SendMailAsync(mail);
        }

        [HttpPost("social/google")]
        public async Task<ActionResult> GoogleSignIn([FromBody] JsonElement body)
        {
            string email = body.TryGetProperty("email", out var emailProp) ? emailProp.GetString() : null;
            string googleSub = body.TryGetProperty("googleSubjectId", out var gProp) ? gProp.GetString() : null;
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(googleSub)) return BadRequest(new { message = "Email and googleSubjectId are required." });

            var acct = await _repo.GetByEmailAsync(email);
            if (acct == null)
            {
                var newAcct = new CustomerAccount
                {
                    CustomerId = Guid.NewGuid(),
                    Email = email,
                    FirstName = body.TryGetProperty("firstName", out var fnProp) ? fnProp.GetString() ?? string.Empty : string.Empty,
                    LastName = body.TryGetProperty("lastName", out var lnProp) ? lnProp.GetString() ?? string.Empty : string.Empty,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    IsActive = true,
                    EmailVerified = true,
                    GoogleSubjectId = googleSub
                };
                acct = await _repo.CreateAsync(newAcct);
            }
            else
            {
                acct.GoogleSubjectId = googleSub;
                acct.EmailVerified = true;
                acct.LastLoginAt = DateTime.UtcNow;
                acct = await _repo.UpdateAsync(acct);
            }
            return Ok(_mapper.Map<CustomerAccountDto>(acct));
        }

        [HttpPost("social/facebook")]
        public async Task<ActionResult> FacebookSignIn([FromBody] JsonElement body)
        {
            string email = body.TryGetProperty("email", out var emailProp) ? emailProp.GetString() : null;
            string facebookId = body.TryGetProperty("facebookUserId", out var fbProp) ? fbProp.GetString() : null;
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(facebookId)) return BadRequest(new { message = "Email and facebookUserId are required." });

            var acct = await _repo.GetByEmailAsync(email);
            if (acct == null)
            {
                var newAcct = new CustomerAccount
                {
                    CustomerId = Guid.NewGuid(),
                    Email = email,
                    FirstName = body.TryGetProperty("firstName", out var fnProp) ? fnProp.GetString() ?? string.Empty : string.Empty,
                    LastName = body.TryGetProperty("lastName", out var lnProp) ? lnProp.GetString() ?? string.Empty : string.Empty,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    IsActive = true,
                    EmailVerified = true,
                    FacebookUserId = facebookId
                };
                acct = await _repo.CreateAsync(newAcct);
            }
            else
            {
                acct.FacebookUserId = facebookId;
                acct.EmailVerified = true;
                acct.LastLoginAt = DateTime.UtcNow;
                acct = await _repo.UpdateAsync(acct);
            }
            return Ok(_mapper.Map<CustomerAccountDto>(acct));
        }
    }
}
