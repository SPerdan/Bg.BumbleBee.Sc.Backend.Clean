using System;
using System.Linq;
using System.Web;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.Layouts;
using Sitecore.Mvc.Pipelines.Response.RenderRendering;
using Sitecore.Rules.ConditionalRenderings;

namespace BG.Foundation.BumbleBeeScSettings.Pipelines
{
    public class VaryByPersonalizationCache : RenderRenderingProcessor
    {
        public override void Process(RenderRenderingArgs args)
        {
            if (args.Rendered) return;

            if (HttpContext.Current == null || !args.Cacheable ||
                args.Rendering.RenderingItem?.InnerItem == null) return;

            var renderingItem = args.Rendering.RenderingItem.InnerItem;

            if (renderingItem?[Templates.Caching.Fields.VaryByPersonalization] != "1") return;

            var allReferences = GetRenderingsForControl(Sitecore.Context.Item, Sitecore.Context.Device).ToList();
            var renderingUniqueId = ID.Parse(args.Rendering.UniqueId);

            var renderingReference = allReferences.FirstOrDefault(i => ID.Parse((string) i.UniqueId).Equals(renderingUniqueId));
            if (renderingReference == null) return;

            var ruleContext = new ConditionalRenderingsRuleContext(allReferences, renderingReference);
            renderingReference.Settings.Rules.RunFirstMatching(ruleContext);
            if (!ruleContext.Reference.Settings.Rules.Rules.Any())
                return;

            var personalizedDatasource = ruleContext.Reference.Settings.DataSource;

            args.CacheKey += string.Concat("_#personalizedData:", personalizedDatasource);
        }

        private RenderingReference[] GetRenderingsForControl(Item contextItem, DeviceItem device)
        {
            if (contextItem != null)
            {
                var renderings = contextItem.Visualization.GetRenderings(device, true);
                return renderings;
            }
            return new RenderingReference[0];
        }
    }
}