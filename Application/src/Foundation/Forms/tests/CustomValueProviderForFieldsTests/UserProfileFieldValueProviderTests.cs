using BG.Foundation.ExternalWebAPI.Models;
using BG.Foundation.Forms.CustomValueProviderForFields;
using BG.Foundation.Forms.Tests.Helpers;
using Sitecore.Data;
using Sitecore.ExperienceForms.ValueProviders;
using Sitecore.Security.Accounts;
using Sitecore.Sites;
using Xunit;

namespace BG.Foundation.Forms.Tests.CustomValueProviderForFieldsTests
{
    public class UserProfileFieldValueProviderTests
    {
        private readonly UserProfileFieldValueProvider _userProfileFieldValueProvider;

        private readonly ContactInformation _contactInformation;
        private const string Email = "john.doe@testing.com";
        private readonly string _contactId = ID.NewID.ToString();

        public UserProfileFieldValueProviderTests()
        {
            _contactInformation = Helper.SetContactInformation(Email, _contactId);
            _userProfileFieldValueProvider = new UserProfileFieldValueProvider();

            Helper.SetClaims(Email, _contactId);
        }

        [Fact]
        public void GetValue_NullUser_ReturnsEmpty()
        {
            var result = _userProfileFieldValueProvider.GetValue(string.Empty);

            Assert.Empty(result.ToString());
        }

        [Fact]
        public void GetValue_ChecksEmail_ReturnsValue()
        {
            var siteContext = Helper.SetFakeContext();
            Helper.MockHttpContextCurrent(true, _contactInformation);
            using (new UserSwitcher(@"extranet\John", true))
            {

                using (new SiteContextSwitcher(siteContext))
                {
                    var result = _userProfileFieldValueProvider.GetValue("email");

                    Assert.NotNull(result);
                    Assert.Equal(Email, result as string);
                }
            }
        }

        [Fact]
        public void GetValue_ChecksNonExistentProperty_ReturnsEmpty()
        {
            var siteContext = Helper.SetFakeContext();
            Helper.MockHttpContextCurrent(true, _contactInformation);
            using (new UserSwitcher(@"extranet\John", true))
            {
                using (new SiteContextSwitcher(siteContext))
                {
                    var result = _userProfileFieldValueProvider.GetValue("testProp");

                    Assert.NotNull(result);
                }
            }
        }

        [Fact]
        public void GetValue_NoSession_ReturnsValue()
        {
            var siteContext = Helper.SetFakeContext();
            Helper.MockHttpContextCurrent(false, _contactInformation);
            using (new UserSwitcher(@"extranet\John", true))
            {
                using (new SiteContextSwitcher(siteContext))
                {
                    var result = _userProfileFieldValueProvider.GetValue("email");

                    Assert.NotNull(result);
                }
            }
        }

        [Fact]
        public void ValueProviderContext_Default_ReturnsValue()
        {
            _userProfileFieldValueProvider.ValueProviderContext = new FieldValueProviderContext();
            var result = _userProfileFieldValueProvider.ValueProviderContext;

            Assert.NotNull(result);
        }
    }
}
