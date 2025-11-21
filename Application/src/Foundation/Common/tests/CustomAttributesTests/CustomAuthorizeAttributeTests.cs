using BG.Foundation.Common.CustomAttributes;
using NSubstitute;
using Sitecore;
using Sitecore.Collections;
using Sitecore.FakeDb.Sites;
using Sitecore.Security.Accounts;
using Sitecore.Sites;
using System.Web.Mvc;
using Xunit;

namespace BG.Foundation.Common.Tests.CustomAttributesTests
{
    public class CustomAuthorizeAttributeTests
    {
        private readonly AuthorizationContext _authorizationContext;
        private readonly CustomAuthorizeAttribute _customAuthorizeAttribute;
        public CustomAuthorizeAttributeTests()
        {
            _authorizationContext = Substitute.For<AuthorizationContext>();
            _customAuthorizeAttribute = new CustomAuthorizeAttribute();
        }

        [Fact]
        public void OnAuthorization_Default_PageModePreview()
        {
            using (new SiteContextSwitcher(SetFakeContext()))
            {
                Context.Site.SetDisplayMode(DisplayMode.Preview, DisplayModeDuration.Remember);
                _customAuthorizeAttribute.OnAuthorization(_authorizationContext);

                Assert.True(Context.PageMode.IsPreview);
            }
        }

        [Fact]
        public void OnAuthorization_Default_Authorized()
        {
            using (new UserSwitcher("VirtualUser", true))
            {
                _customAuthorizeAttribute.OnAuthorization(_authorizationContext);

                Assert.True(Context.User.IsAuthenticated);
            }
        }

        [Fact]
        public void OnAuthorization_Default_Unathorized()
        {

            _customAuthorizeAttribute.OnAuthorization(_authorizationContext);
            var result = _authorizationContext.Result as HttpUnauthorizedResult;

            Assert.NotNull(result);
            Assert.Equal(result.StatusCode.ToString(), BumbleBeeScSettings.Constants.HttpStatusCode.Unauthorized);
        }

        private static FakeSiteContext SetFakeContext()
        {
            return new FakeSiteContext(new StringDictionary
            {
                ["enableWebEdit"] = "true",
                ["masterDatabase"] = "master",
                ["enablePreview"] = "true"
            });
        }
    }
}
