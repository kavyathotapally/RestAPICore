
using Common.Token;


namespace Common.Tests.Token
{
    public class AccessTokenTests
    {
        private readonly string secret = "test-secret";

        // Test 1: Verify that Create() returns an object
        [Fact]
        public void Test_CreateAccessToken()
        {
            // Arrange
            string clientId = "123-S";
            string userId = "1001";
            string permsCode = "ADMIN";
            DateTimeOffset fixedUtcNow = new DateTimeOffset(2026, 12, 2, 10, 0, 0, TimeSpan.Zero);
            FakeTimeProvider timeProvider = new FakeTimeProvider(fixedUtcNow);
            DateTime expectedExpiry = fixedUtcNow.UtcDateTime
                .AddHours(5)
                .AddMinutes(30)
                .AddMinutes(30);

            // Act
            AccessToken result = AccessToken.Create(
                clientId,
                secret,
                30,
                userId,
                permsCode,
                timeProvider
            );



            // Assert
            Assert.NotNull(result);
            Assert.Equal(clientId, result.clientId);
            Assert.Equal(userId, result.userId);
            Assert.Equal(permsCode, result.permsCode);
            Assert.Equal(expectedExpiry, result.dtExpiry);

        }

        // Test 5: Verify getValue() output
        [Fact]
        public void Test_GetValue()
        {
            // Arrange
            string clientId = "123-S";
            string userId = "1001";
            string permsCode = "ADMIN";
            DateTimeOffset fixedUtcNow = new DateTimeOffset(2026, 12, 2, 10, 0, 0, TimeSpan.Zero);
            FakeTimeProvider timeProvider = new FakeTimeProvider(fixedUtcNow);
            DateTime expectedExpiry = fixedUtcNow.UtcDateTime
                .AddHours(5)
                .AddMinutes(30)
                .AddMinutes(30);

            AccessToken token = AccessToken.Create(
                clientId,
                secret,
                30,
                userId,
                permsCode,
                timeProvider
            );

            // Act
            string result = token.getValue();

            // Assert
            Assert.Equal("F2C86E7F707793F5BF7ED35AADC82417|123-S|202612021600|1001|ADMIN", result);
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
        [InlineData("F2C86E7F707793F5BF7ED35AADC82417|123-S|202612021600|1001|ADMIN", "123-S", "1001", "ADMIN", "", "", "TY", "", "", 0, true)]
        [InlineData("F2C86E7F707793F5BF7ED35AADC82417|123-S|202612021600|1001|ADMIN|963696635|name", "123-S", "1001", "ADMIN", "963696635", "name", "TY", "", "", 0, true)]
        [InlineData("F2C86E7F707793F5BF7ED35AADC82417|123-S|202612021600|1001|ADMIN|963696635|name|OTA", "123-S", "1001", "ADMIN", "963696635", "name", "OTA", "", "", 0, true)]
        [InlineData("B257CBDAD17609FADC72C965F92E508F|333-S|202612021600||ADMIN", "333-S", "", "ADMIN", "", "", "TY", "", "", 0, true)]
        [InlineData("85A054990B12F7CF7AA38F26FC9C7017|333-S|202612021600|source|ADMIN", "333-S", "source", "ADMIN", "", "", "TY", "source", "", 0, true)]
        [InlineData("1B88AC569256672B372467D45CE15CE9|333-S|202612021600|source 676765sr6|ADMIN", "333-S", "source 676765sr6", "ADMIN", "", "", "TY", "source", "676765sr6", 0, true)]
        [InlineData("4CF92236FBF83A2FC951FD8AE6194340|333-S|202612021600|source 6 676765sr6|ADMIN", "333-S", "source 6 676765sr6", "ADMIN", "", "", "TY", "source", "676765sr6", 6, true)]
        [InlineData("A763C66DA3BEDE97C2F3A68FAB25AC1D|333-S|202612021600|source 40 676765sr6 another|ADMIN", "333-S", "source 40 676765sr6 another", "ADMIN", "", "", "TY", "source", "676765sr6", 40, true)]
        public void Test_CheckTokenValidityAndExpiry(string token, string clientId, string userId, string permsCode, string mobileNo, string username, string platform, string tySource, string tySessionId, int tySourceVersion, bool expectedIsValid)
        {
            // Arrange
            DateTimeOffset fixedUtcNow = new DateTimeOffset(2026, 12, 2, 10, 0, 0, TimeSpan.Zero);
            FakeTimeProvider timeProvider = new FakeTimeProvider(fixedUtcNow);
            DateTime expectedExpiry = fixedUtcNow.UtcDateTime
                .AddHours(5)
                .AddMinutes(30)
                .AddMinutes(30);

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
        [InlineData("CB3DFD2481F464F48CB6FC46122BEB49|123-S|202610021600|1001|ADMIN", "Access Token Expired")]
        public void Test_TokenLength(string token, string expectedMessage)
        {
            // Arrange
            DateTimeOffset fixedUtcNow = new DateTimeOffset(2026, 12, 2, 10, 0, 0, TimeSpan.Zero);
            FakeTimeProvider timeProvider = new FakeTimeProvider(fixedUtcNow);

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
            private readonly DateTimeOffset utcNow = new DateTimeOffset(2026, 12, 2, 10, 0, 0, TimeSpan.Zero);

            public FakeTimeProvider(DateTimeOffset utcNow)
            {
                this.utcNow = utcNow;
            }

            public override DateTimeOffset GetUtcNow()
            {
                return this.utcNow;
            }
        }
    }
}
