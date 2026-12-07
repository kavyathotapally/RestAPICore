using Common.Models;
using Common.Token;
using RedisCache.Entities;
using RedisCache.Redis;
using System.Text.Json;
using TYRestAPI.Models;

namespace TYRestAPI.Services
{
    public class TYAuthService
    {

        private readonly RedisFactory _redisFactory;

        private readonly AccessTokenOptions tokenOptions;

        public TYAuthService(RedisFactory _redisFactory, AccessTokenOptions tokenOptions)
        {
            this._redisFactory = _redisFactory;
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
