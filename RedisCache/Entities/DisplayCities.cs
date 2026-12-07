using StackExchange.Redis;
using System.Text.Json;


namespace RedisCache.Entities
{

    public class DisplayCities
    {

        private readonly IDatabase _redis;
        private readonly string redisKey;

        public DisplayCities(IDatabase redis, int version = 2)
        {
            _redis = redis;

            var evars = new string[] { };
            this.redisKey = new RedisCacheKey.Builder("displaycities").WithVersion(version).Build(evars);
        }

        public async Task<List<CityFields>> GetCitiesAsync()
        {
            var itr = _redis.HashScanAsync(redisKey);
            var cities = new List<CityFields>();
            foreach (var entry in await itr.ToListAsync())
            {
                var cityField = JsonSerializer.Deserialize<CityFields>(entry.Value.ToString(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (cityField != null)
                {
                    cities.Add(cityField);
                }
            }

            return cities;
        }

        public class CityFields
        {
            public string name { get; set; } = string.Empty;
            public string city_id { get; set; } = string.Empty;
            public string? lat_long { get; set; }
            public string? state { get; set; }
        }
                  
        
       
    }
}
