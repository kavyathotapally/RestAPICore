using Common.DB.MySql;
using Microsoft.Extensions.Configuration;
using System.Data;


namespace Common.DB.MySQL
{
    public class GDSDBRepository : MySqlService
    {
        public GDSDBRepository(IConfiguration configuration, CacheService cacheService) : base(configuration, cacheService, "gdsdb")
        {
        }


        public async Task<int> AgentLoginAsync(string loginId, string password, string clientType, int? userSubAgentId)
        {
            var parameters = new Dictionary<string, object>
            {
                { "LOGIN_ID", loginId },
                { "PASSWORD", password },
                { "USER_TYPE", clientType },
                { "SUB_AGENT_ID", userSubAgentId ?? (object)DBNull.Value }
            };

            DataSet result = await ExecuteStoredProcedureAsync("SP_VALIDATE_AGENT_AND_USER_CREDENTIALS_V2", parameters);

            if (result == null || result.Tables.Count == 0 || result.Tables[0].Rows.Count == 0)
            {
                return 0;
            }

            DataRow dr = result.Tables[0].Rows[0];

            if (dr["CLIENT_ID"] == DBNull.Value)
                return 0;

            return Convert.ToInt32(dr["CLIENT_ID"]);
        }

        public async Task<string> GetOTADetailsAsync(string clientId, string ClientSecret, string userId)
        {


            return null;



        }
    }
}
