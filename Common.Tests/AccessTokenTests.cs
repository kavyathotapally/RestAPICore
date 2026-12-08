
using Common.Token;


namespace Common.Tests.Token
{
    public class AccessTokenTests
    {
        private readonly string secret = "test-secret";
        private readonly FakeTimeProvider timeProvider = new FakeTimeProvider();

        [Fact]
        public void Test_CreateRejectsInvalidArguments()
        {
            Assert.Throws<ArgumentException>(() =>
                AccessToken.Create("", secret, 30, "1001", "ADMIN", timeProvider));
            Assert.Throws<ArgumentException>(() =>
                AccessToken.Create("123-S", "", 30, "1001", "ADMIN", timeProvider));
            Assert.Throws<ArgumentNullException>(() =>
                AccessToken.Create("123-S", secret, 30, null!, "ADMIN", timeProvider));
            Assert.Throws<ArgumentNullException>(() =>
                AccessToken.Create("123-S", secret, 30, "1001", null!, timeProvider));
            Assert.Throws<ArgumentNullException>(() =>
                AccessToken.Create("123-S", secret, 30, "1001", "ADMIN", null!));
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                AccessToken.Create("123-S", secret, 0, "1001", "ADMIN", timeProvider));
        }

        [Fact]
        public void Test_GenerateToken()
        {
            // Arrange
            string clientId = "123-S";
            string userId = "1001";
            string permsCode = "ADMIN";
            DateTime istDateTime = timeProvider.GetUtcNow().UtcDateTime
                .AddHours(5)
                .AddMinutes(30);

            DateTime expectedExpiry = istDateTime.AddMinutes(30);

            // Act
            AccessToken result = AccessToken.Create(
                clientId,
                secret,
                30,
                userId,
                permsCode,
                timeProvider
            );
            string token = result.getValue();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(clientId, result.clientId);
            Assert.Equal(userId, result.userId);
            Assert.Equal(permsCode, result.permsCode);
            Assert.Equal(expectedExpiry, result.dtExpiry);
            Assert.Equal("F2C86E7F707793F5BF7ED35AADC82417|123-S|202612021600|1001|ADMIN", token);

        }

        // Test 6: Verify MD5 hash
        [Theory]
        [InlineData("test", "098f6bcd4621d373cade4e832627b4f6")]
        [InlineData("hello", "5d41402abc4b2a76b9719d911017c592")]
        [InlineData("123", "202cb962ac59075b964b07152d234b70")]
        [InlineData("50", "c0c7c76d30bd3dcaefc96f40275bdc0a")]
        public void Test_GenerateHash(string userId, string expectedHash)
        {
            // Act
            string actualHash = AccessToken.CreateHash(userId).ToLower();

            // Assert
            Assert.Equal(expectedHash, actualHash);
        }



        [Theory]
        [InlineData("F2C86E7F707793F5BF7ED35AADC82417|123-S|202612021600|1001|ADMIN", "123-S", "1001", "ADMIN", "", "", "TY", "", "", 0)]
        [InlineData("F2C86E7F707793F5BF7ED35AADC82417|123-S|202612021600|1001|ADMIN|963696635|name", "123-S", "1001", "ADMIN", "963696635", "name", "TY", "", "", 0)]
        [InlineData("F2C86E7F707793F5BF7ED35AADC82417|123-S|202612021600|1001|ADMIN|963696635|name|OTA", "123-S", "1001", "ADMIN", "963696635", "name", "OTA", "", "", 0)]
        [InlineData("B257CBDAD17609FADC72C965F92E508F|333-S|202612021600||ADMIN", "333-S", "", "ADMIN", "", "", "TY", "", "", 0)]
        [InlineData("85A054990B12F7CF7AA38F26FC9C7017|333-S|202612021600|source|ADMIN", "333-S", "source", "ADMIN", "", "", "TY", "source", "", 0)]
        [InlineData("1B88AC569256672B372467D45CE15CE9|333-S|202612021600|source 676765sr6|ADMIN", "333-S", "source 676765sr6", "ADMIN", "", "", "TY", "source", "676765sr6", 0)]
        [InlineData("4CF92236FBF83A2FC951FD8AE6194340|333-S|202612021600|source 6 676765sr6|ADMIN", "333-S", "source 6 676765sr6", "ADMIN", "", "", "TY", "source", "676765sr6", 6)]
        [InlineData("A763C66DA3BEDE97C2F3A68FAB25AC1D|333-S|202612021600|source 40 676765sr6 another|ADMIN", "333-S", "source 40 676765sr6 another", "ADMIN", "", "", "TY", "source", "676765sr6 another", 40)]
        public void Test_CheckTokenValidityAndExpiry(string token, string clientId, string userId, string permsCode, string mobileNo, string username, string platform, string tySource, string tySessionId, int tySourceVersion)
        {
            // Arrange
            DateTime istDateTime = timeProvider.GetUtcNow().UtcDateTime
                .AddHours(5)
                .AddMinutes(30);

            DateTime expectedExpiry = istDateTime.AddMinutes(30);

            // Act
            var result = AccessToken.check(token, secret, timeProvider);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(clientId, result.clientId);
            Assert.Equal(userId, result.userId);
            Assert.Equal(permsCode, result.permsCode);
            Assert.Equal(expectedExpiry, result.dtExpiry);
            Assert.Equal(username, result.username);
            Assert.Equal(mobileNo, result.mobileNo);
            Assert.Equal(platform, result.platform);
            Assert.Equal(tySource, result.tySource);
            Assert.Equal(tySessionId, result.tySessionId);
            Assert.Equal(tySourceVersion, result.tySourceVersion);
        }

        [Theory]
        [InlineData("", "Invalid Access Token")]
        [InlineData("F2C86E7F707793F5BF7ED35AADC82417|123-S", "Invalid Access Token")]
        [InlineData("F2C86E7F707793F5BF7ED35AADC82417|123-S|202612021600|1001", "Invalid Access Token")]
        [InlineData("F2C86E7F707793F5BF7ED35AADC82417|123-S|202610021600|1001|ADMIN", "Invalid Access Token")]
        [InlineData("F2C86E7F707793F5BF7ED35AADC82417|123-S|invalid|1001|ADMIN", "Invalid Access Token Expiry")]
        [InlineData("CB3DFD2481F464F48CB6FC46122BEB49|123-S|202610021600|1001|ADMIN", "Access Token Expired")]
        public void Test_CheckInvalidTokens(string token, string expectedMessage)
        {
            // Act
            var exception = Assert.Throws<Exception>(() =>
            {
                AccessToken.check(token, secret, timeProvider);
            });

            // Assert
            Assert.Equal(expectedMessage, exception.Message);
        }

        private sealed class FakeTimeProvider : TimeProvider
        {
            private readonly DateTimeOffset utcNow;

            public FakeTimeProvider()
            {
                this.utcNow = new DateTimeOffset(2026, 12, 2, 10, 0, 0, TimeSpan.Zero);
            }

            public override DateTimeOffset GetUtcNow()
            {
                return this.utcNow;
            }
        }
    }
}
