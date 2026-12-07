using System.Security.Cryptography;
using System.Text;

namespace Common.Token

{
    public class AccessToken
    {

        public static AccessToken check(string inputAccessToken, string tokenSecret)
        {
            return check(inputAccessToken, tokenSecret, TimeProvider.System);
        }

        internal static AccessToken check(string inputAccessToken, string tokenSecret, TimeProvider timeProvider)
        {
            AccessToken accessToken = new AccessToken(inputAccessToken, tokenSecret, timeProvider);

            if (!accessToken.checkValidity())
            {
                throw new Exception("Invalid Access Token");
            }

            if (!accessToken.checkExpiry())
            {
                throw new Exception("Access Token Expired");
            }

            return accessToken;
        }

        public static AccessToken Create(string clientId, string tokenSecret, int expiryMinutes, string userId = Authorization.ADMIN_USER_ID, string permsCode = Authorization.ADMIN_PERMS_CODE)
        {
            return Create(clientId, tokenSecret, expiryMinutes, userId, permsCode, TimeProvider.System);
        }

        internal static AccessToken Create(string clientId, string tokenSecret, int expiryMinutes, string userId, string permsCode, TimeProvider timeProvider)
        {
            return new AccessToken(clientId, tokenSecret, expiryMinutes, userId, permsCode, timeProvider);
        }


        private readonly TimeProvider timeProvider;
        private const string DELIM = "|";
        private const string SECONDARY_DELIM = " ";
        private string tokenSecret;
        private string clientHash;
        public string clientId { get; private set; }
        public DateTime dtExpiry { get; private set; }
        public string userId { get; private set; }
        public string permsCode { get; private set; }

        // wallet user details
        public string? username { get; private set; }
        public string? mobileNo { get; private set; }
        public string? platform { get; private set; }

        public string tySource { get; private set; } = "";
        public int tySourceVersion { get; private set; } = 0;
        public string tySessionId { get; private set; } = "";

        private AccessToken(string accessToken, string tokenSecret, TimeProvider timeProvider)
        {
            this.timeProvider = timeProvider;
            this.tokenSecret = tokenSecret;
            this.readAccessToken(accessToken);
        }

        private AccessToken(string clientId, string tokenSecret, int expiryMinutes, string userId, string permsCode, TimeProvider timeProvider)
        {
            this.timeProvider = timeProvider;
            this.clientId = clientId;
            this.tokenSecret = tokenSecret;
            this.userId = userId;
            this.permsCode = permsCode;
            this.dtExpiry = Utils.getCurrentIstTime(timeProvider) + new TimeSpan(0, expiryMinutes, 0);
        }



        public string getValue()
        {
            string clientHash = this.generateClientHash();
            string[] accessTokenParts = {
                clientHash
                ,this.clientId
                ,this.dtExpiry.ToString("yyyyMMddHHmm")
                ,this.userId
                ,this.permsCode
            };
            return String.Join(DELIM, accessTokenParts);
        }

        private bool checkExpiry()
        {
            if (this.clientId == "333-S")
            {
                return true;
            }

            return Utils.getCurrentIstTime(this.timeProvider) < this.dtExpiry;
        }

        private bool checkValidity()
        {
            string outputHash = this.generateClientHash();
            return outputHash == this.clientHash;
        }
        private void readAccessToken(string accessToken)
        {
            string[] accessTokenParts = accessToken.Split(DELIM.ToArray());
            if (accessTokenParts.Length > 4)
            {
                this.clientHash = accessTokenParts[0];
                this.clientId = accessTokenParts[1];
                string strExpiry = accessTokenParts[2];
                int yyyy = Convert.ToInt32(strExpiry.Substring(0, 4));
                int MM = Convert.ToInt32(strExpiry.Substring(4, 2));
                int dd = Convert.ToInt32(strExpiry.Substring(6, 2));
                int HH = Convert.ToInt32(strExpiry.Substring(8, 2));
                int mm = Convert.ToInt32(strExpiry.Substring(10, 2));

                this.dtExpiry = new DateTime(yyyy, MM, dd, HH, mm, 0);
                this.userId = accessTokenParts[3];
                this.permsCode = accessTokenParts[4];
                try
                {
                    if (this.clientId == "333-S")
                    {
                        string[] tySourceDetailsArr = this.userId.Split(SECONDARY_DELIM.ToArray());
                        if (tySourceDetailsArr.Length == 1)
                        {
                            this.tySource = tySourceDetailsArr[0];
                        }
                        else if (tySourceDetailsArr.Length == 2)
                        {
                            this.tySource = tySourceDetailsArr[0];
                            this.tySessionId = tySourceDetailsArr[1];
                        }
                        else if (tySourceDetailsArr.Length == 3)
                        {
                            this.tySource = tySourceDetailsArr[0];
                            if (!String.IsNullOrEmpty(tySourceDetailsArr[1]))
                            {
                                this.tySourceVersion = Convert.ToInt32(tySourceDetailsArr[1]);
                            }
                            this.tySessionId = tySourceDetailsArr[2];
                        }
                    }
                }
                catch (Exception)
                { }

                // for wallet username and mobile number
                string? mnumber = accessTokenParts.ElementAtOrDefault(5);
                string? uname = accessTokenParts.ElementAtOrDefault(6);
                string? platform = accessTokenParts.ElementAtOrDefault(7);
                this.username = String.IsNullOrEmpty(uname) ? "" : uname;
                this.mobileNo = String.IsNullOrEmpty(mnumber) ? "" : mnumber;
                this.platform = String.IsNullOrEmpty(platform) ? "TY" : platform;
            }
            else
            {
                throw new Exception("Invalid Access Token");
            }
        }

        private string generateClientHash()
        {
            string[] payloadParts = {
                this.clientId
                ,this.dtExpiry.ToString("yyyyMMddHHmm")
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

