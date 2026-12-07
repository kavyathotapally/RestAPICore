using System.Text.Json.Serialization;

namespace AgentRestAPI.Models
{
    public class AgentAuthResponse
    {
        [JsonPropertyName("accessToken")]
        public string AccessToken { get; set; }

        public OldAuthDetails OldAuth { get; set; }

        public class OldAuthDetails
        {
            public string Key { get; set; }
            public int UserId { get; set; }
        }
    }
}
