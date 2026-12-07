using System.Collections.Concurrent;

namespace Common.DB.MySQL
{
    public class CacheService
    {
        private readonly ConcurrentDictionary<string, int> _cache = new();

        public int AddOrUpdate(string key, int limit) => _cache.AddOrUpdate(key, 0, (_, old) => (old + 1) % limit);
    }
}
