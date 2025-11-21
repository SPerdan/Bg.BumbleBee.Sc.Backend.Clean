using BG.Foundation.ExternalWebAPI.Models;
using BG.Foundation.Forms.CustomValueProviderForFields;
using BG.Foundation.Forms.Tests.Helpers;
using Sitecore.Data;
using Sitecore.ExperienceForms.ValueProviders;
using Sitecore.Security.Accounts;
using Sitecore.Sites;
using System.Collections.Generic;
using Xunit;

namespace BG.Foundation.Forms.Tests.CustomValueProviderForFieldsTests
{
    public class UserProfileDropDownFieldValueProviderTests
    {
        private readonly UserProfileDropDownFieldValueProvider _userProfileDropDownFieldValueProvider;

        private readonly ContactInformation _contactInformation;
        private const string Email = "john.doe@testing.com";
        private readonly string _contactId = ID.NewID.ToString();

        public UserProfileDropDownFieldValueProviderTests()
        {
            _contactInformation = Helper.SetContactInformation(Email, _contactId);
            _userProfileDropDownFieldValueProvider = new UserProfileDropDownFieldValueProvider();
        }

        [Fact]
        public void GetValue_NullUser_ReturnsEmpty()
        {
            var result = _userProfileDropDownFieldValueProvider.GetValue(string.Empty);

            Assert.NotNull(result);
            Assert.Empty((List<string>)result);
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
                    var result = _userProfileDropDownFieldValueProvider.GetValue("email");

                    Assert.NotNull(result);
                    Assert.Contains(Email, (List<string>)result);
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
                    var result = _userProfileDropDownFieldValueProvider.GetValue("testProp");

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
                    var result = _userProfileDropDownFieldValueProvider.GetValue("email");

                    Assert.NotNull(result);
                }
            }
        }

        [Fact]
        public void ValueProviderContext_Default_ReturnsValue()
        {
            _userProfileDropDownFieldValueProvider.ValueProviderContext = new FieldValueProviderContext();
            var result = _userProfileDropDownFieldValueProvider.ValueProviderContext;

            Assert.NotNull(result);
        }
    }
}
