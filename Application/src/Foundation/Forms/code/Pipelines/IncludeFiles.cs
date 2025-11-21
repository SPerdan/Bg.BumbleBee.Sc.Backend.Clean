using System.Configuration;
using System.Web;

namespace BG.Foundation.Forms.Pipelines
{
    public class IncludeFiles : Sitecore.ExperienceForms.Mvc.Pipelines.RenderForm.IncludeFiles
    {
        protected override void IncludePath(HttpContextBase httpContext, string filePath, bool script)
        {
            var assetVersion = ConfigurationManager.AppSettings[BumbleBeeScSettings.Constants.AssetSettings.PackageVersion];
            
            var filePathWithCacheInfo = filePath.Replace(BumbleBeeScSettings.Constants.AssetSettings.AssetVersionParameter, assetVersion);
            base.IncludePath(httpContext, filePathWithCacheInfo, script);
        }
    }
}
