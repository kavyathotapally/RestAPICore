using Common.Models;
using Common.Token;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text.Encodings.Web;

namespace Common.Authentication
{
    public class AccessTokenHandler  : AuthenticationHandler<AuthenticationSchemeOptions>
    {

        private readonly AccessTokenOptions tokenOptions;
        public AccessTokenHandler(IOptionsMonitor<AuthenticationSchemeOptions> options,ILoggerFactory logger, UrlEncoder encoder,IOptions<AccessTokenOptions> tokenOptions)
     : base(options, logger, encoder)
        {
            this.tokenOptions = tokenOptions.Value;
        }
       



        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            string token = Request.Headers["access-token"].ToString();

            if (string.IsNullOrEmpty(token))
            {
                return Task.FromResult(
                    AuthenticateResult.NoResult());
            }

            try
            {
               
                var accessToken = AccessToken.check(token, tokenOptions.TokenSecret );

                if (accessToken == null)
                {
                    return Task.FromResult(
                        AuthenticateResult.Fail("Invalid or expired token"));
                }

                var claims = new[]
                {
                    new Claim(ClaimTypes.Name, accessToken.userId),
                    new Claim("ClientId", accessToken.clientId)
                };

                var identity = new ClaimsIdentity(claims, Scheme.Name);
                var principal = new ClaimsPrincipal(identity);

                var ticket = new AuthenticationTicket(principal, Scheme.Name);

                return Task.FromResult(
                    AuthenticateResult.Success(ticket));
            }
            catch
            {
                return Task.FromResult(
                    AuthenticateResult.Fail("Invalid access token"));
            }
        }
    }
}