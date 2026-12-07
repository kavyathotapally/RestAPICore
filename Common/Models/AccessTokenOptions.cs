namespace Common.Models
{
    public class AccessTokenOptions
    {
        public string TokenSecret { get; set; } = string.Empty;
        public int ExpiryMinutes { get; set; }
    }
}
