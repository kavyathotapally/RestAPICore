using AgentRestAPI.Models;
using Common.DB.MySQL;
using Common.Models;
using Common.Token;
using Microsoft.Extensions.Options;

namespace AgentRestAPI.Services
{
    public class AgentAuthService
    {

        private readonly GDSDBRepository repository;
        private readonly AccessTokenOptions tokenOptions;

        public AgentAuthService(GDSDBRepository repository, IOptions<AccessTokenOptions> tokenOptions)
        {
            this.repository = repository;
            this.tokenOptions = tokenOptions.Value;
        }

        public async Task<AgentAuthResponse> AuthAsync(string loginId, string password, string clientType, int? userSubAgentId)

        {
            switch (userSubAgentId)
            {
                case 9542:
                    if (loginId == "mantistech")
                    {
                        clientType = "A";
                    }
                    else
                    {
                        clientType = "S";
                    }
                    break;
                default:
                    clientType = "U";
                    break;
            }

            int userId = await repository.AgentLoginAsync(loginId, password, clientType, userSubAgentId);
            if (userId <= 0)
            {
                throw new Exception("Invalid credentials");
            }

            string clientId = userId.ToString() + "-" + clientType;


            AccessToken accessToken = AccessToken.Create(clientId, tokenOptions.TokenSecret, tokenOptions.ExpiryMinutes);

            return new AgentAuthResponse
            {
                AccessToken = accessToken.getValue(),
                OldAuth = new AgentAuthResponse.OldAuthDetails
                {
                    Key = AccessToken.CreateHash(userId.ToString()),
                    UserId = userId
                }
            };
        }
    }
}
