using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.Abstractions;
using Sitecore.Configuration;
using Sitecore.Mvc.Pipelines.Response.GetPageItem;

namespace BG.Project.BGWebsite.Pipelines
{
    public class PageItemProcessorError : GetPageItemProcessor
    {
        public PageItemProcessorError(BaseClient baseClient) : base(baseClient)
        {
        }
        public override void Process(GetPageItemArgs args)
        {
            if (args.Result != null || Sitecore.Context.Site == null)
            {
                return;
            }

            var pageNotFound = ItemExtensions.GetItemByPath(Settings.GetSetting(Constants.SitecoreData.ItemNotFoundUrl,
                Constants.SitecoreData.DefaultPageNotFoundUrl));

            if (pageNotFound != null)
            {
                args.ProcessorItem = pageNotFound;
                args.Result = pageNotFound;
                Sitecore.Context.Item = pageNotFound;
            }
        }
    }
}