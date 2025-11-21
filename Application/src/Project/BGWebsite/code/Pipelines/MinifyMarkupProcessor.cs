using BG.Project.BGWebsite.Services;
using BG.Project.BGWebsite.Utils;
using Sitecore.Pipelines.HttpRequest;
using System;
using System.Linq;

namespace BG.Project.BGWebsite.Pipelines
{
    public class MinifyMarkupProcessor : HttpRequestProcessor
    {
        public override void Process(HttpRequestArgs args)
        {
            if (!ShouldMinify(args))
            {
                return;
            }

            args.HttpContext.Response.Filter = new MinifiedStream(args.HttpContext.Response.Filter);
        }

        protected bool ShouldMinify(HttpRequestArgs args)
        {
            if (!MinifyMarkupService.GetShouldMinificationProceed())
            {
                return false;
            }

            var minificationExcludedUrlPaths = MinifyMarkupService.GetMinificationExcludedUrlPaths();

            if (minificationExcludedUrlPaths.Count == 0 || minificationExcludedUrlPaths.Exists(urlPath => args.HttpContext.Request.Url.OriginalString.Contains(urlPath)))
            {
                return false;
            }

            if (args.HttpContext.Request.AcceptTypes == null || !args.HttpContext.Request.AcceptTypes.Any(a => a.Equals("text/html", StringComparison.InvariantCultureIgnoreCase)))
            {
                return false;
            }

            return true;
        }
    }
}