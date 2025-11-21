using Sitecore.Data.Items;
using Sitecore.Events;
using System;

namespace BG.Foundation.Multisite.Infrastructure.Sites
{
    public class AddSiteProcessor
    {
        public void OnSiteAdded(object obj, EventArgs eventArgs)
        {
            if (!(Event.ExtractParameter(eventArgs, 0) is Item parameter) || parameter.Parent == null || parameter.Parent.Name != "Sites" || parameter.TemplateName != "Site template" && parameter.TemplateName != "Site link template")
                return;
            var newItem = new[]
            {
                parameter
            };
            Sitecore.Shell.Framework.Items.MoveLast(newItem);
            MultiSitesManager.ArrangeSitesContext(newItem);
        }
    }
}