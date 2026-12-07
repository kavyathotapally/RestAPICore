using Common.Token;

namespace TYRestAPI.Models
{
    public class TYAuthRequest
    {

        public int ClientId { get; set; }

        public string ClientSecret { get; set; } = string.Empty;

        public string UserId { get; set; } = Authorization.ADMIN_USER_ID;
    }
}
