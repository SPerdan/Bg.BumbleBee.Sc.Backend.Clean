using BG.Foundation.ADB2C.Models;
using BG.Foundation.ExternalWebAPI.Models;
using Sitecore.Data;
using Sitecore.FakeDb.Sites;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Reflection;
using System.Security.Claims;
using System.Threading;
using System.Web;
using System.Web.SessionState;
using StringDictionary = Sitecore.Collections.StringDictionary;

namespace BG.Foundation.Forms.Tests.Helpers
{
    public static class Helper
    {
        public static NameValueCollection AddValue(this NameValueCollection headers, string key, string value)
        {
            Type t = headers.GetType();
            t.InvokeMember("MakeReadWrite", BindingFlags.InvokeMethod | BindingFlags.NonPublic | BindingFlags.Instance, null, headers, null);
            t.InvokeMember("InvalidateCachedArrays", BindingFlags.InvokeMethod | BindingFlags.NonPublic | BindingFlags.Instance, null, headers, null);
            t.InvokeMember("BaseAdd", BindingFlags.InvokeMethod | BindingFlags.NonPublic | BindingFlags.Instance, null, headers, new object[] { key, new System.Collections.ArrayList() { value } });
            t.InvokeMember("MakeReadOnly", BindingFlags.InvokeMethod | BindingFlags.NonPublic | BindingFlags.Instance, null, headers, null);
            return headers;
        }

        public static ContactInformation SetContactInformation(string email, string contactId)
        {
            return new ContactInformation
            {
                Email = email,
                CurrentUserProfile = new UserProfile
                {
                    ContactId = contactId,
                    Email = email
                }
            };
        }

        public static void SetClaims(string email, string contactId)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.NameIdentifier, ID.NewID.ToString()),
                new Claim("contactId", contactId),
            };
            var identity = new ClaimsIdentity(claims, "TestAuthType");
            var claimsPrincipal = new ClaimsPrincipal(identity);
            Thread.CurrentPrincipal = claimsPrincipal;
        }

        public static void MockHttpContextCurrent(bool setSession, ContactInformation contactInformation)
        {
            var httpRequest = new HttpRequest("", "http://localhost/", "");
            var httpResponse = new HttpResponse(new StringWriter());

            var httpContext = new HttpContext(httpRequest, httpResponse);
            var sessionContainer =
                new HttpSessionStateContainer("id",
                    new SessionStateItemCollection(),
                    new HttpStaticObjectsCollection(),
                    10,
                    true,
                    HttpCookieMode.AutoDetect,
                    SessionStateMode.InProc,
                    false);
            httpContext.Items["AspSession"] =
                typeof(HttpSessionState)
                    .GetConstructor(
                        BindingFlags.NonPublic | BindingFlags.Instance,
                        null,
                        CallingConventions.Standard,
                        new[] { typeof(HttpSessionStateContainer) },
                        null)
                    ?.Invoke(new object[] { sessionContainer });

            HttpContext.Current = httpContext;

            if (!setSession)
            {
                return;
            }

            HttpContext.Current.Session.Add("UserProfile", contactInformation);
        }

        public static FakeSiteContext SetFakeContext()
        {
            // Arrange
            return new FakeSiteContext(new StringDictionary
            {
                ["database"] = "master",
                ["enableWebEdit"] = "false",
                ["PageMode.IsNormal"] = "true"

            });
        }
    }
}
