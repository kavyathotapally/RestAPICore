using StackExchange.Redis;
using System.Text.Json;

namespace RedisCache.Entities
{
    public class AgentDetails
    {
        private readonly IDatabase _redis;
        private readonly string redisKey;

        public AgentDetails(IDatabase redis, int agentId)
        {
            _redis = redis;

            var evars = new string[] { agentId.ToString() };
            this.redisKey = new RedisCacheKey.Builder("agent").Build(evars);
        }

        public async Task<AgentFields?> GetAgentDetailsAsync()
        {
            var result = await _redis.StringGetAsync(redisKey);

            if (string.IsNullOrEmpty(result))
                return null;

            return JsonSerializer.Deserialize<AgentFields>(result.ToString(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        public async Task<bool> ValidateClientSecret(string secret)
        {
            AgentFields? details = await GetAgentDetailsAsync();

            if (details == null)
            {
                return false;
            }

            if (details.client_secret != secret)
            {
                return false;
            }

            return true;
        }

        public class AgentFields
        {
            public int client_id { get; set; }
            public string client_secret { get; set; } = string.Empty;
            public int sub_agent_id { get; set; }
            public string sub_agent_name { get; set; } = string.Empty;
            public string login_id { get; set; } = string.Empty;
            public string password { get; set; } = string.Empty;
            public bool is_active { get; set; }
            public string email_id { get; set; } = string.Empty;
            public decimal comm_pct { get; set; }
            public decimal? comm_pct_ac { get; set; } = null;
            public decimal balance_oth { get; set; }
            public decimal comm_pct_lower { get; set; }
            public decimal comm_pct_lower_ac { get; set; }
            public decimal service_charge_sit_nac { get; set; }
            public decimal service_charge_sit_ac { get; set; }
            public decimal service_charge_slp_nac { get; set; }
            public decimal service_charge_slp_ac { get; set; }
            public bool is_prepaid { get; set; }
            public string mobile_for_updates { get; set; } = string.Empty;
            public int commission_rule { get; set; }
            public int sa_type { get; set; }
            public int? visibility { get; set; } = 4;
            public bool restrict_ip { get; set; } = true;
            public string reg_email { get; set; } = string.Empty;
            public int[] prov_ids { get; set; } = Array.Empty<int>();
            public decimal cancel_pct { get; set; }
            public int parentSubAgentId { get; set; } // one level up entity-id  for eg: for a sub_agent one level up is distributor.
            public int isRegularAgent { get; set; }
        }
    }
}
