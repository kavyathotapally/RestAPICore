using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace Common.Token

{
    public class AccessToken
    {
        private const string DELIM = "|";
        private const string SECONDARY_DELIM = " ";

        private const string SPECIAL_CLIENT_ID = "333-S";
        private const string DATE_FORMAT = "yyyyMMddHHmm";

        private readonly TimeProvider timeProvider;
        private readonly string tokenSecret;

        private string clientHash = string.Empty;

        public string clientId { get; private set; } = string.Empty;
        public string userId { get; private set; } = string.Empty;
        public string permsCode { get; private set; } = string.Empty;
        public DateTime dtExpiry { get; private set; }

        public string? username { get; private set; }
        public string? mobileNo { get; private set; }
        public string? platform { get; private set; }

        public string tySource { get; private set; } = string.Empty;
        public int tySourceVersion { get; private set; }
        public string tySessionId { get; private set; } = string.Empty;

        private AccessToken(string tokenSecret, TimeProvider timeProvider)
        {
            this.timeProvider = timeProvider;
            this.tokenSecret = tokenSecret;
        }


        public static AccessToken check(string inputAccessToken, string tokenSecret)
        {
            return check(inputAccessToken, tokenSecret, TimeProvider.System);
        }

        internal static AccessToken check(string inputAccessToken, string tokenSecret, TimeProvider timeProvider)
        {
            AccessToken accessToken = new AccessToken(tokenSecret, timeProvider);
            accessToken.readAccessToken(inputAccessToken);

            if (!accessToken.checkValidity())
                throw new Exception("Invalid Access Token");

            if (!accessToken.checkExpiry())
                throw new Exception("Access Token Expired");

            return accessToken;
        }

        public static AccessToken Create(string clientId, string tokenSecret, int expiryMinutes, string userId = Authorization.ADMIN_USER_ID, string permsCode = Authorization.ADMIN_PERMS_CODE)
        {
            return Create(clientId, tokenSecret, expiryMinutes, userId, permsCode, TimeProvider.System);
        }

        internal static AccessToken Create(string clientId, string tokenSecret, int expiryMinutes, string userId, string permsCode, TimeProvider timeProvider)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(clientId);
            ArgumentException.ThrowIfNullOrWhiteSpace(tokenSecret);
            ArgumentNullException.ThrowIfNull(userId);
            ArgumentNullException.ThrowIfNull(permsCode);
            ArgumentNullException.ThrowIfNull(timeProvider);

            if (expiryMinutes <= 0)
                throw new ArgumentOutOfRangeException(nameof(expiryMinutes));

            return new AccessToken(tokenSecret, timeProvider)
            {
                clientId = clientId,
                userId = userId,
                permsCode = permsCode,
                dtExpiry = Utils.getCurrentIstTime(timeProvider)
                    .AddMinutes(expiryMinutes)
            };
        }

        public string getValue()
        {
            string clientHash = this.generateClientHash();

            string[] accessTokenParts = {
                clientHash
                ,this.clientId
                ,this.dtExpiry.ToString(DATE_FORMAT)
                ,this.userId
                ,this.permsCode
            };
            return String.Join(DELIM, accessTokenParts);
        }

        private bool checkExpiry()
        {
            if (this.clientId == SPECIAL_CLIENT_ID)
            {
                return true;
            }

            return Utils.getCurrentIstTime(this.timeProvider) < this.dtExpiry;
        }

        private bool checkValidity()
        {
            string expectedHash = this.generateClientHash();
            byte[] expected = Encoding.ASCII.GetBytes(expectedHash);
            byte[] actual = Encoding.ASCII.GetBytes(this.clientHash);

            return actual.Length == expected.Length &&
                CryptographicOperations.FixedTimeEquals(
                    actual,
                    expected);
        }
        private void readAccessToken(string accessToken)
        {
            string[] accessTokenParts = accessToken.Split(DELIM.ToArray());
            if (accessTokenParts.Length < 5)
                throw new Exception("Invalid Access Token");

            this.clientHash = accessTokenParts[0];
            this.clientId = accessTokenParts[1];
            string strExpiry = accessTokenParts[2];

            if (!DateTime.TryParseExact(
                strExpiry,
                DATE_FORMAT,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime expiry))
            {
                throw new Exception("Invalid Access Token Expiry");
            }
            this.dtExpiry = expiry;
            this.userId = accessTokenParts[3];
            this.permsCode = accessTokenParts[4];

            if (clientId == SPECIAL_CLIENT_ID)
                ReadTySource();

            // for wallet username and mobile number
            string? mnumber = accessTokenParts.ElementAtOrDefault(5);
            string? uname = accessTokenParts.ElementAtOrDefault(6);
            string? platform = accessTokenParts.ElementAtOrDefault(7);
            this.username = String.IsNullOrEmpty(uname) ? "" : uname;
            this.mobileNo = String.IsNullOrEmpty(mnumber) ? "" : mnumber;
            this.platform = String.IsNullOrEmpty(platform) ? "TY" : platform;
        }

        private void ReadTySource()
        {
            try
            {
                string[] details = userId.Split(
                SECONDARY_DELIM,
                StringSplitOptions.None);

                tySource = details[0];

                if (details.Length == 2)
                {
                    tySessionId = details[1];
                }
                else if (details.Length >= 3)
                {
                    if (!string.IsNullOrEmpty(details[1]))
                    {
                        int.TryParse(
                            details[1],
                            NumberStyles.Integer,
                            CultureInfo.InvariantCulture,
                            out int version);

                        tySourceVersion = version;
                    }

                    tySessionId = string.Join(
                        SECONDARY_DELIM,
                        details,
                        2,
                        details.Length - 2);
                }
            }
            catch
            {
                this.tySource = string.Empty;
                this.tySessionId = string.Empty;
                this.tySourceVersion = 0;
            }
        }


        private string generateClientHash()
        {
            string[] payloadParts = {
                this.clientId
                ,this.dtExpiry.ToString(DATE_FORMAT)
                ,this.userId
                ,this.permsCode
                ,this.tokenSecret
            };

            string payload = String.Join(DELIM, payloadParts);
            return CreateHash(payload).ToUpper();
        }

        public static string CreateHash(string text)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] input = Encoding.UTF8.GetBytes(text);
                byte[] hash = md5.ComputeHash(input);


                return BitConverter.ToString(hash)
                    .Replace("-", "")
                    .ToLowerInvariant();
            }
        }
    }
}

