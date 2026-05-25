using System;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CmsSync.Infrastructure.Auth
{
    /// <summary>
    /// basic Authentication handler for consumer API requests.
    /// supports one regular user and one admin user.
    /// </summary>
    public class UserBasicAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        public UserBasicAuthenticationHandler(
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder)
            : base(options, logger, encoder)
        {
        }

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!Request.Headers.ContainsKey("Authorization"))
            {
                return Task.FromResult(AuthenticateResult.Fail("Missing Authorization header."));
            }

            try
            {
                var authHeader = AuthenticationHeaderValue.Parse(Request.Headers["Authorization"]!);
                if (authHeader.Scheme != "Basic" || string.IsNullOrEmpty(authHeader.Parameter))
                {
                    return Task.FromResult(AuthenticateResult.Fail("Invalid Authorization header."));
                }

                var credentialBytes = Convert.FromBase64String(authHeader.Parameter);
                var credentials = Encoding.UTF8.GetString(credentialBytes).Split(':', 2);
                if (credentials.Length != 2)
                {
                    return Task.FromResult(AuthenticateResult.Fail("Invalid Basic auth format."));
                }

                var email = credentials[0];
                var password = credentials[1];

                bool isAdmin = false;

                if (email == BasicAuthDefaults.AdminUserEmail && password == BasicAuthDefaults.AdminUserPassword)
                {
                    isAdmin = true;
                }
                else if (email != BasicAuthDefaults.RegularUserEmail || password != BasicAuthDefaults.RegularUserPassword)
                {
                    Logger.LogWarning("User Basic auth failed for {Email}", email);
                    return Task.FromResult(AuthenticateResult.Fail("Invalid username or password."));
                }

                var claims = new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, email),
                    new Claim(ClaimTypes.Name, email),
                    new Claim(ClaimTypes.Email, email),
                    new Claim(ClaimTypes.Role, isAdmin ? "Admin" : "User")
                };
                var identity = new ClaimsIdentity(claims, Scheme.Name);
                var principal = new ClaimsPrincipal(identity);
                var ticket = new AuthenticationTicket(principal, Scheme.Name);

                Logger.LogInformation("User Basic auth succeeded for {Email} (Admin={IsAdmin})", email, isAdmin);
                return Task.FromResult(AuthenticateResult.Success(ticket));
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error parsing User Basic auth header");
                return Task.FromResult(AuthenticateResult.Fail("Invalid Authorization header."));
            }
        }
    }
}
