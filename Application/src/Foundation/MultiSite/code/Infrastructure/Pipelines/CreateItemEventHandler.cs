using BG.Foundation.BumbleBeeScSettings;
using Sitecore;
using Sitecore.Configuration;
using Sitecore.Data;
using Sitecore.Data.Events;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;
using Sitecore.Events;
using Sitecore.Layouts;
using System;
using System.Linq;

namespace BG.Foundation.Multisite.Infrastructure.Pipelines
{
    public class CreateItemEventHandler
    {
        public void OnItemCreated(object sender, EventArgs args)
        {
            var eventArgs = args as SitecoreEventArgs;

            var itemCreatedEventArgs = eventArgs?.Parameters[0] as ItemCreatedEventArgs;
            var savedItem = itemCreatedEventArgs?.Item;

            if (Context.Device == null || savedItem == null || savedItem.Database.Name != BumbleBeeScSettings.Constants.SitecoreTerms.Master 
                || savedItem.Template.BaseTemplates.Concat(savedItem.Template.BaseTemplates.SelectMany(t => t.BaseTemplates))
                    .All(tt => tt.ID != Templates.PageTemplatesIds.ContentPageTemplateID))
            {
                return;
            }

            var renderings = savedItem.Visualization.GetRenderings(Context.Device, true).ToList();
            var renderingsSettings = savedItem.Database.GetItem(Settings.GetSetting(MultiSite.Constants.Items.RenderingsDataSourcesFolder))?
                .Children.Where(t => t.TemplateID == Templates.RenderingDatasourceSetting.ID);

            if (renderingsSettings == null)
            {
                return;
            }

            foreach (var renderingSetting in renderingsSettings)
            {
                var rendering = renderings?.SingleOrDefault(t => t.WebEditDisplayName == renderingSetting.Name);
                if (rendering == null)
                {
                    continue;
                }

                SetRenderingDatasource(savedItem, rendering.UniqueId, renderingSetting.Fields[Templates.RenderingDatasourceSetting.Fields.DefaultDatasource].Value);
            }
        }

        public static void SetRenderingDatasource(Item item, string uniqueId, string relativePath)
        {
            var sharedLayout = GetSharedLayout(item);
            var finalLayout = GetFinalLayout(item);

            SetRenderingDatasource(uniqueId, item, sharedLayout, relativePath);
            SetRenderingDatasource(uniqueId, item, finalLayout, relativePath);

            ItemUtil.SetLayoutDetails(item, sharedLayout.ToXml(), finalLayout.ToXml());
        }

        private static void SetRenderingDatasource(string uniqueId, Item item, LayoutDefinition sharedLayout, string relativePath)
        {
            foreach (DeviceDefinition currentDevice in sharedLayout.Devices)
            {
                var rendering = currentDevice?.GetRenderingByUniqueId(ID.Parse(uniqueId).ToString());

                if (rendering == null || !string.IsNullOrEmpty(rendering.Datasource))
                {
                    continue;
                }

                var dataSourcePath = item.Paths.FullPath.Split(new[] { MultiSite.Constants.Items.HomeItemDelimiter }, StringSplitOptions.None)[0] 
                                     + relativePath;
                var dataSource = item.Database.GetItem(dataSourcePath);

                rendering.Datasource = dataSource?.ID.ToString();
            }
        }

        private static LayoutDefinition GetFinalLayout(Item item)
            => GetLayoutDefinition(item, FieldIDs.FinalLayoutField);
        private static LayoutDefinition GetSharedLayout(Item item)
            => GetLayoutDefinition(item, FieldIDs.LayoutField);
        private static LayoutDefinition GetLayoutDefinition(Item item, ID fieldId)
            => LayoutDefinition.Parse(LayoutField.GetFieldValue(item.Fields[fieldId]));
    }
}
