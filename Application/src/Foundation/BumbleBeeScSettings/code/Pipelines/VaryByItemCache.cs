using System.Web;
using Sitecore;
using Sitecore.Mvc.Pipelines.Response.RenderRendering;

namespace BG.Foundation.BumbleBeeScSettings.Pipelines
{
    public class VaryByItemCache : RenderRenderingProcessor
    {
        public override void Process(RenderRenderingArgs args)
        {
            if (args.Rendered) return;

            if (HttpContext.Current == null || !args.Cacheable ||
                args.Rendering.RenderingItem?.InnerItem == null) return;

            var renderingItem = args.Rendering.RenderingItem.InnerItem;

            if (renderingItem[Templates.Caching.Fields.VaryByItem] != "1") return;

            var currentItemId = Context.Item.ID.ToShortID();
            args.CacheKey += "_#ciid:" + currentItemId;
        }
    }
}