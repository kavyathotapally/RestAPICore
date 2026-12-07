
using AgentRestAPI.Entities;
using RedisCache.Entities;
using RedisCache.Redis;

namespace AgentRestAPI.Services
{
    public class AgentCityService
    {
        private readonly RedisFactory _redisFactory;

        public AgentCityService(RedisFactory redisFactory)
        {
            this._redisFactory = redisFactory;

        }

        public async Task<CityListResponse?> GetAgentCityListResponse()
        {
            var redisSlave = _redisFactory.GetDatabase(RedisInstanceType.ProdRedis, SlaveOrMaster.Slave);

            DisplayCities details = new DisplayCities(redisSlave);

            var result = await details.GetCitiesAsync();

            var cities = result.Select(x => new CityListResponse.CityItem
            {
                CityId = Convert.ToInt32(x.city_id),
                IsPackage = false,
                City = x.name
            }).ToList();

            return new CityListResponse
            {
                success = true,
                data = cities
            };
        }
    }


}

