using Common.Models;
using Common.Token;
using OTARestAPI.Models;
using RedisCache.Entities;
using RedisCache.Redis;
using System.Text.Json;

namespace OTARestAPI.Services
{
    public class OTAAuthService
    {

        private readonly RedisFactory _redisFactory;

        private readonly AccessTokenOptions tokenOptions;

        public OTAAuthService(RedisFactory redisFactory, AccessTokenOptions tokenOptions)
        {
            this._redisFactory = redisFactory;
            this.tokenOptions = tokenOptions;
        }

        public async Task<string?> AuthAsync(int clientId, string ClientSecret, string UserId)
        {
            var redisSlave = _redisFactory.GetDatabase(RedisInstanceType.ProdRedis, SlaveOrMaster.Slave);
            var agentDetailsCache = new AgentDetails(redisSlave, clientId);

            bool isValid = await agentDetailsCache.ValidateClientSecret(ClientSecret);
            if (!isValid)
            {
                throw new Exception("Invallid Credentials");
            }

            string strClientId = clientId + "-" + "S";
            AccessToken accessToken = AccessToken.Create(strClientId, tokenOptions.TokenSecret, tokenOptions.ExpiryMinutes, userId: UserId);

            return accessToken.getValue();
        }
    }
}
