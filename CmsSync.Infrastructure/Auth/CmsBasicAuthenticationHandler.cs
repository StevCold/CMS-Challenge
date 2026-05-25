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
    /// basic Authentication handler for CMS webhook requests.
    /// only the single CMS credential pair is accepted.
    /// </summary>
    public class CmsBasicAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        public CmsBasicAuthenticationHandler(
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

                var username = credentials[0];
                var password = credentials[1];

                if (username != BasicAuthDefaults.CmsUsername || password != BasicAuthDefaults.CmsPassword)
                {
                    Logger.LogWarning("CMS Basic auth failed for user {Username}", username);
                    return Task.FromResult(AuthenticateResult.Fail("Invalid username or password."));
                }

                var claims = new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, username),
                    new Claim(ClaimTypes.Name, username),
                    new Claim(ClaimTypes.Role, "CMS")
                };
                var identity = new ClaimsIdentity(claims, Scheme.Name);
                var principal = new ClaimsPrincipal(identity);
                var ticket = new AuthenticationTicket(principal, Scheme.Name);

                Logger.LogInformation("CMS Basic auth succeeded for user {Username}", username);
                return Task.FromResult(AuthenticateResult.Success(ticket));
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error parsing CMS Basic auth header");
                return Task.FromResult(AuthenticateResult.Fail("Invalid Authorization header."));
            }
        }
    }
}
