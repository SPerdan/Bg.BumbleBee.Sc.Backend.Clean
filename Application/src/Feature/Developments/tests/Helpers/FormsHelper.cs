using Sitecore.FakeDb.Sites;
using System.Collections.Generic;
using System.IO;
using System.Web;
using StringDictionary = Sitecore.Collections.StringDictionary;

namespace BG.Feature.Developments.Tests.Helpers
{
    public static class FormsHelper
    {
        public static void SetHttpContext(string queryString = "")
        {

            var request = new HttpRequest("", "http://tempuri.org", queryString)
            {
                Browser = new HttpBrowserCapabilities
                {
                    Capabilities = new Dictionary<string, string> { ["browser"] = "chrome" }
                }
            };
            HttpContext.Current = new HttpContext(
                request,
                new HttpResponse(new StringWriter())
            );
        }

        public static FakeSiteContext SetFakeContext(string extraRootPath = "")
        {
            // Arrange
            return new FakeSiteContext(new StringDictionary
            {
                ["database"] = "master",
                ["rootPath"] = "/sitecore/content" + extraRootPath,
                ["startItem"] = "/Home",
                ["scheme"] = "https",
                ["name"] = "websiteName",
            });
        }
    }
}
