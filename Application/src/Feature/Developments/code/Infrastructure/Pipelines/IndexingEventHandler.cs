using Sitecore.Abstractions;
using Sitecore.Configuration;
using Sitecore.ContentSearch;
using System;

namespace BG.Feature.Developments.Infrastructure.Pipelines
{
    public sealed class IndexingEventHandler
    {
        public void IndexingEndedHandler(object sender, EventArgs args)
        {
#pragma warning disable CS0618 // 'IEvent' is obsolete: 'Use Sitecore.Kernel!Sitecore.Abstractions.BaseEventManager instead.'
            var name = ContentSearchManager.Locator.GetInstance<IEvent>().ExtractParameter<string>(args, 0);
#pragma warning restore CS0618 // 'IEvent' is obsolete: 'Use Sitecore.Kernel!Sitecore.Abstractions.BaseEventManager instead.'
            if (name != Settings.GetSetting(Constants.IndexingEvenHandler.PropertiesWebIndex))
            {
                return;
            }

            var index = ContentSearchManager.GetIndex(Settings.GetSetting(Constants.IndexingEvenHandler.DevelopmentsPagesWebIndex));
            index.Rebuild(IndexingOptions.ForcedIndexing);
        }
    }
}