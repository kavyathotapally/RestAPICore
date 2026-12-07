using Microsoft.Extensions.Configuration;
using StackExchange.Redis;
using System.Collections.Concurrent;

namespace RedisCache.Redis
{
    public enum RedisInstanceType
    {
        ProdRedis,
        ProvRedis
    }

    public enum SlaveOrMaster
    {
        Master,
        Slave
    }

    public class RedisOptions
    {
        public Dictionary<string, RedisInstanceConfig> Instances { get; set; } = new();

        public class RedisInstanceConfig
        {
            public string? Master { get; set; }
            public string[] Slaves { get; set; } = Array.Empty<string>();
        }
    }

    public class RedisFactory : IDisposable
    {
        private readonly ConcurrentDictionary<RedisInstanceType, RedisGroup> _groups = new();
        private readonly ConcurrentDictionary<string, ConnectionMultiplexer> _multiplexers = new(StringComparer.OrdinalIgnoreCase);

        public RedisFactory(IConfiguration configuration)
        {
            var options = new RedisOptions();
            configuration.GetSection("Redis").Bind(options);

            if (options?.Instances != null)
            {
                foreach (var kv in options.Instances)
                {
                    if (Enum.TryParse<RedisInstanceType>(kv.Key, ignoreCase: true, out var instanceType))
                    {
                        var cfg = kv.Value;
                        if (!string.IsNullOrWhiteSpace(cfg.Master) || cfg.Slaves.Length > 0)
                        {
                            var master = string.IsNullOrWhiteSpace(cfg.Master) ? cfg.Slaves[0] : cfg.Master;
                            var slaves = cfg.Slaves.Length > 0 ? cfg.Slaves : new[] { master };
                            var group = new RedisGroup
                            {
                                MasterEndpoints = master,
                                SlaveEndpoints = slaves,
                                SlaveCounter = 0
                            };

                            _groups[instanceType] = group;
                        }
                    }
                }
            }
        }

        public IDatabase GetDatabase(RedisInstanceType instanceType, SlaveOrMaster role = SlaveOrMaster.Master, int db = 0)
        {
            var conn = GetConnection(instanceType, role);
            return conn.GetDatabase(db);
        }

        private ConnectionMultiplexer GetMultiplexer(string endpoint)
        {
            return _multiplexers.GetOrAdd(endpoint, ep => ConnectionMultiplexer.Connect(ep));
        }

        private ConnectionMultiplexer GetConnection(RedisInstanceType instanceType, SlaveOrMaster role = SlaveOrMaster.Master)
        {
            if (!_groups.TryGetValue(instanceType, out var group))
                throw new KeyNotFoundException($"Redis instance {instanceType} is not registered.");

            ConnectionMultiplexer multiplexer;

            if (role == SlaveOrMaster.Master)
            {
                string endpoint = group.MasterEndpoints;
                multiplexer = GetMultiplexer(endpoint);
            }
            else
            {
                var idx = Interlocked.Increment(ref group.SlaveCounter);
                var i = Math.Abs(idx) % group.SlaveEndpoints.Length;
                string endpoint = group.SlaveEndpoints[i];
                multiplexer = GetMultiplexer(endpoint);
            }

            return multiplexer;
        }

        public void Dispose()
        {
            foreach (var kv in _multiplexers)
            {
                try
                {
                    kv.Value.Close();
                    kv.Value.Dispose();
                }
                catch { }
            }

            _multiplexers.Clear();
            _groups.Clear();
        }

        private class RedisGroup
        {
            public string MasterEndpoints { get; set; } = string.Empty;
            public string[] SlaveEndpoints { get; set; } = Array.Empty<string>();
            public int SlaveCounter;
        }
    }
}