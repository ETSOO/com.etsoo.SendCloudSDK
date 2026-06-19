using com.etsoo.Address;
using com.etsoo.SendCloudSDK;
using com.etsoo.SMS;
using Microsoft.Extensions.Configuration;
using System.Text;

namespace com.etsoo.SendCloudSDKTests
{
    [TestClass]
    public class SMSClientTests
    {
        readonly SMSClient client;

        // find the UserSecretId we added in the csproj file
        readonly IConfigurationRoot builder = new ConfigurationBuilder().AddUserSecrets<SMSClientTests>().Build();

        string SMSUser => builder["SMSUser"] ?? string.Empty;
        string SMSKey => builder["SMSPassword"] ?? string.Empty;
        string Mobile => builder["Mobile"] ?? string.Empty;
        string IntlMobile => builder["IntlMobile"] ?? string.Empty;

        public SMSClientTests()
        {
            client = new SMSClient(new SMSClientOptions { SMSUser = SMSUser, SMSKey = SMSKey }, new HttpClient());
            client.AddTemplate(new TemplateItem(TemplateKind.Code, "762226", Region: "CN", Languages: ["zh-CN", "zh-Hans"], Default: true));
            client.AddTemplate(new TemplateItem(TemplateKind.Code, "762227", Default: true));
        }

        [TestMethod]
        public void SMSClient_ConfigurationInit_Tests()
        {
            // Arrange
            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(@$"{{
                ""SMS"": {{
                    ""SMSUser"": ""{SMSUser}"",
                    ""SMSKey"": ""{SMSKey}"",
                    ""Region"": ""CN"",
                    ""Templates"": [
                        {{
                            ""Kind"": ""Code"",
                            ""TemplateId"": ""762226"",
                            ""Region"": ""CN"",
                            ""Language"": ""zh-CN"",
                            ""Default"": true
                        }},
                        {{
                            ""Kind"": ""Code"",
                            ""TemplateId"": ""762227"",
                            ""Default"": true
                        }}
                    ]
                }}
            }}"));

            var options = new ConfigurationBuilder().AddJsonStream(stream).Build().GetSection("SMS").Get<SMSClientOptions>();
            Assert.IsNotNull(options);

            // Act
            var client = new SMSClient(options!, new HttpClient());

            // Assert
            Assert.AreEqual("CN", client.Region.Id);
            Assert.AreEqual("CN", client.GetTemplate(TemplateKind.Code, "762226")?.Region);
        }

        [TestMethod]
        public async Task SendCodeAsync_Tests()
        {
            // Arrange
            var mobile = AddressRegion.CreatePhone(Mobile);
            if (mobile == null)
            {
                Assert.Fail("Mobile phone number is invalid");
                return;
            }

            // Act
            var result = await client.SendCodeAsync(mobile, "123456");

            // Assert
            Assert.AreEqual(true, result.Ok);
        }

        [TestMethod]
        public async Task SendIntlCodeAsync_Tests()
        {
            if (string.IsNullOrEmpty(IntlMobile))
            {
                // Ignore if the international mobile phone number is not provided
                return;
            }

            // Arrange
            var mobile = AddressRegion.CreatePhone(IntlMobile);
            if (mobile == null)
            {
                Assert.Fail("International mobile phone number is invalid");
                return;
            }

            // Act
            var result = await client.SendCodeAsync(mobile, "654321");

            // Assert
            Assert.AreEqual(true, result.Ok);
        }
    }
}
