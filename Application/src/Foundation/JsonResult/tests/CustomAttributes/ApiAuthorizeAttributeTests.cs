using BG.Foundation.JsonResults.CustomAttributes;
using BG.Foundation.JsonResults.Models;
using NSubstitute;
using Sitecore.FakeDb.Sites;
using Sitecore.Security.Accounts;
using Sitecore.Security.Authentication;
using System.Web.Mvc;
using Xunit;

namespace BG.Foundation.JsonResults.Tests.CustomAttributes
{
    public class ApiAuthorizeAttributeTests
    {
        [Fact]
        public void ApiAuthorizeAttributeTests_OnAuthorization_Unauthorized()
        {
            var authContext = Substitute.For<AuthorizationContext>();
            var apiAuthorizationAttribute = new ApiAuthorizeAttribute();
            apiAuthorizationAttribute.OnAuthorization(authContext);
            var result = authContext.Result as JsonDotNetResult;

            Assert.NotNull(result);

            var response = result.Data as JsonResponseModel<object>;

            Assert.NotNull(response);
            Assert.NotNull(response.Status);
            Assert.Equal(response.Status, BumbleBeeScSettings.Constants.HttpStatusCode.Unauthorized);
        }

        [Fact]
        public void ApiAuthorizeAttributeTests_OnAuthorization_Authorized()
        {
            using (new UserSwitcher("VirtualUser", true))
            {
                var authorizationContext = Substitute.For<AuthorizationContext>();
                var apiAuthorizationAttribute = new ApiAuthorizeAttribute();
                apiAuthorizationAttribute.OnAuthorization(authorizationContext);

                Assert.True(Sitecore.Context.User.IsAuthenticated);
            }
        }

        [Fact]
        public void ApiAuthorizeAttributeTests_OnAuthorization_UserNotExist()
        {
            var context = new FakeSiteContext("domain");

            using (new FakeSiteContextSwitcher(context))
            {
                using (new AuthenticationSwitcher(Substitute.For<AuthenticationProvider>()))
                {
                    var authorizationContext = Substitute.For<AuthorizationContext>();
                    var apiAuthorizationAttribute = new ApiAuthorizeAttribute();
                    apiAuthorizationAttribute.OnAuthorization(authorizationContext);
                    var result = authorizationContext.Result as JsonDotNetResult;

                    Assert.NotNull(result);

                    var response = result.Data as JsonResponseModel<object>;

                    Assert.NotNull(response);
                    Assert.NotNull(response.Status);
                    Assert.Equal(response.Status, BumbleBeeScSettings.Constants.HttpStatusCode.Unauthorized);
                }
            }
        }
    }
}
