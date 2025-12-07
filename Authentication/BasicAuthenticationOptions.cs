using Helpers;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;

namespace Authentication
{
    public class BasicAuthenticationOptions : AuthenticationSchemeOptions
    {

    }

    public class CustomAuthenticationHandler : AuthenticationHandler<BasicAuthenticationOptions>
    {
        private readonly ICustomAuthenticationManager _customAuthenticationManager;

        public CustomAuthenticationHandler(
            IOptionsMonitor<BasicAuthenticationOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder,
            ISystemClock clock,
            ICustomAuthenticationManager customAuthenticationManager)
            : base(options, logger, encoder, clock)
        {
            _customAuthenticationManager = customAuthenticationManager;
        }

        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (Request.Path.StartsWithSegments("/swagger") || Request.Path == "/swagger/index.html")
            {
                return AuthenticateResult.NoResult();
            }

            var endpointFeature = Request.HttpContext.Features.Get<IEndpointFeature>();
            var endpoint = endpointFeature?.Endpoint;
            if (endpoint?.Metadata?.GetMetadata<IAllowAnonymous>() != null)
            {
                var claims = new List<Claim>
                    {
                          new Claim("x-user-id", "1"),
                         new Claim("x-company-id", "ALL")
                    };

                var identity = new ClaimsIdentity(claims, Scheme.Name);
                var principals = new ClaimsPrincipal(identity);
                var ticket = new AuthenticationTicket(principals, Scheme.Name);
                return AuthenticateResult.Success(ticket);
                //return AuthenticateResult.NoResult();
            }

            if (!Request.Headers.ContainsKey("Authorization"))
            {
                return await GenerateUnauthorizedResponse("Request doesn't contain Authorization header");
            }

            var authHeader = Request.Headers["Authorization"].ToString();
            if (!authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                return await GenerateUnauthorizedResponse("Invalid Authorization header format");
            }

            string token = authHeader.Substring("Bearer ".Length).Trim();
            if (string.IsNullOrEmpty(token))
            {
                return await GenerateUnauthorizedResponse("No token provided");
            }

            if (!Request.Headers.ContainsKey("x-user-id") || string.IsNullOrEmpty(Request.Headers["x-user-id"]))
            {
                return await GenerateUnauthorizedResponse("x-user-id header is missing or empty");
            }

            if (!Request.Headers.ContainsKey("x-company-id") || string.IsNullOrEmpty(Request.Headers["x-company-id"]))
            {
                return await GenerateUnauthorizedResponse("x-company-id header is missing or empty");
            }


            return ValidateToken(token);
        }

        private async Task<AuthenticateResult> GenerateUnauthorizedResponse(string message)
        {
            var errorResponse = new StandardResponse
            {
                status = "401",
                data = new ErrorClass
                {
                    InternalMessage = "Unauthorized",
                    UserMessage = message,
                    Code = "401"
                }
            };

            var result = JsonConvert.SerializeObject(errorResponse);
            Context.Response.ContentType = "application/json";
            Context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await Context.Response.WriteAsync(result);

            return AuthenticateResult.Fail(message);
        }

        private AuthenticateResult ValidateToken(string token)
        {
            var tokenKey = "5EAB1B1E5F6416A1A9C2D4EB2C9B86D99E66A067C6F3A65E73F8D4C0A6C1B4DA";
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(tokenKey);

            try
            {
                //var principal = tokenHandler.ValidateToken(token, new TokenValidationParameters
                //{
                //    ValidateIssuerSigningKey = true,
                //    IssuerSigningKey = new SymmetricSecurityKey(key),
                //    ValidateIssuer = false,
                //    ValidateAudience = false,
                //    ClockSkew = TimeSpan.Zero
                //}, out SecurityToken validatedToken);

                var principal = tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ClockSkew = TimeSpan.Zero
                }, out SecurityToken validatedToken);


                var userIdClaim = principal.FindFirst("x-user-id")?.Value; 
                var companyIdClaim = principal.FindFirst("x-company-id")?.Value; 


                var requestUserId = Request.Headers["x-user-id"].ToString();
                var requestCompanyId = Request.Headers["x-company-id"].ToString();
                var prefix = Request.Headers["x-prefix-id"].ToString();


                if (userIdClaim == requestUserId && companyIdClaim == requestCompanyId)
                {
                    var claims = new List<Claim>
                    {
                         new Claim("x-user-id", userIdClaim),
                         new Claim("x-company-id", companyIdClaim),
                         new Claim("x-prefix-id", prefix??""),
                    };

                    var identity = new ClaimsIdentity(claims, Scheme.Name);
                    var principals = new ClaimsPrincipal(identity);
                    var ticket = new AuthenticationTicket(principals, Scheme.Name);
                    return AuthenticateResult.Success(ticket);
                }
                else
                {
                    return AuthenticateResult.Fail("User ID and Company ID in token do not match the request headers.");
                }
            }
            catch (SecurityTokenExpiredException)
            {
                return AuthenticateResult.Fail("Token has expired.");
            }
            catch (SecurityTokenException ex)
            {
                return AuthenticateResult.Fail($"Token validation failure: {ex.Message}");
            }
            catch (Exception ex)
            {
                return AuthenticateResult.Fail($"Unexpected error during token validation: {ex.Message}");
            }
        }
    }
}