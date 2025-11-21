using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Sitecore.Data.Items;
using Sitecore.Events;

namespace BG.Feature.Developments.Infrastructure.Pipelines
{
    public class ItemEventHandler
    {
        public void OnItemSaving(object sender, EventArgs args)
        {
            var item = Event.ExtractParameter(args, 0) as Item;
            var itemChanges = Event.ExtractParameter(args, 1) as ItemChanges;
            if (item.Database.Name == Foundation.BumbleBeeScSettings.Constants.SitecoreTerms.Master &&
                item.TemplateID.Equals(Templates.DynamicsData.Property.ID) &&
                itemChanges.FieldChanges.Contains(Templates.DynamicsData.Property.Fields.ReleaseToInternet) &&
                itemChanges.FieldChanges[Templates.DynamicsData.Property.Fields.ReleaseToInternet].Value.Equals(bool.TrueString))
            {
                item[Templates.DynamicsData.Property.Fields.ReleaseToInternetDate] = Sitecore.DateUtil.ToIsoDate(DateTime.UtcNow);
            }
        }
    }
}