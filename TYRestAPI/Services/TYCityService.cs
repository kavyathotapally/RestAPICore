using RedisCache.Entities;
using RedisCache.Redis;
using TYRestAPI.Entities;

namespace TYRestAPI.Services
{
    public class TYCityService
    {

        private readonly RedisFactory _redisFactory;

        public TYCityService(RedisFactory redisFactory)
        {
            this._redisFactory = redisFactory;

        }

        public async Task<CityListResponse?> GetTYCityDetailsAsync()
        {
            var redisSlave = _redisFactory.GetDatabase(RedisInstanceType.ProdRedis,SlaveOrMaster.Slave);

            DisplayCities details = new DisplayCities(redisSlave);

            var result = await details.GetCitiesAsync();

            var cities = result.Where(x => !string.IsNullOrEmpty(x.name)).Select(x => x.name)
                .ToList();

            return new CityListResponse
            {
                success = true,
                data = cities
            };
        }
    }
}
