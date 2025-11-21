using Sitecore.Mvc.Extensions;
using Sitecore.Mvc.Presentation;

namespace BG.Foundation.BaseTemplates.Models
{
    public class ThemeSettings
    {
        public ThemeSettings()
        {
            var rendering = RenderingContext.CurrentOrNull?.Rendering;

            if (rendering == null)
            {
                return;
            }

            var themeParam = rendering.Parameters[Templates.Theme.Fields.Theme_FieldName].ValueOrEmpty();

            this.Theme = !string.IsNullOrWhiteSpace(themeParam) ? Sitecore.Context.Database.GetItem(themeParam).Fields["Value"].Value : string.Empty;
        }

        public string Theme { get; set; }
    }
}