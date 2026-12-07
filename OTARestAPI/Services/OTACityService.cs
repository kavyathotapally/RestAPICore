using OTARestAPI.Entities;
using RedisCache.Entities;
using RedisCache.Redis;

namespace OTARestAPI.Services
{
    public class OTACityService
    {
        private readonly RedisFactory _redisFactory;

        public OTACityService(RedisFactory redisFactory)
        {
            this._redisFactory = redisFactory;

        }

        public async Task<CityListResponse?> GetOTACityDetailsAsync()
        {
            var redisSlave = _redisFactory.GetDatabase(RedisInstanceType.ProdRedis, SlaveOrMaster.Slave);

            DisplayCities details = new DisplayCities(redisSlave);

            var result = await details.GetCitiesAsync();

            var cities = result.Select(x => new CityListResponse.CityItem
            {
                CityId = Convert.ToInt32(x.city_id),
                City = x.name,
                State = x.state
            }).ToList();

            return new CityListResponse
            {
                success = true,
                data = cities
            };
        }
    }
}
