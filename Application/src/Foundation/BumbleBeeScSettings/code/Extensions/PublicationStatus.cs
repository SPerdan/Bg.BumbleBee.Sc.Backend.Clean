using Sitecore;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.Globalization;
using Sitecore.Shell.Applications.ContentEditor.Gutters;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace BG.Foundation.BumbleBeeScSettings.Extensions
{
    [ExcludeFromCodeCoverage]
    public class PublicationStatus : GutterRenderer
    {
        internal static readonly ID PublishingTargetsFolder = new ID(Constants.PublicationStatus.PublishingTargetsFolder);
        internal static readonly ID TargetDatabaseField = new ID(Constants.PublicationStatus.TargetDatabaseField);

        public enum PublishedState
        {
            NotPublished,
            SemiPublished,
            Published
        }

        protected override GutterIconDescriptor GetIconDescriptor(Item item)
        {
            if (Context.ContentDatabase.Name == Constants.SitecoreTerms.Core)
            {
                return null;
            }

            var publishingTargetsFolder = Context.ContentDatabase.GetItem(PublishingTargetsFolder);

            if (publishingTargetsFolder == null)
            {
                return null;
            }

            var publishingTargetsDatabases = publishingTargetsFolder.GetChildren().Select(x => x[TargetDatabaseField]);

            if (publishingTargetsDatabases == null)
            {
                return null;
            }

            var publishedState = PublishedState.NotPublished;

            foreach (var databaseName in publishingTargetsDatabases)
            {
                if (Database.GetDatabase(databaseName).GetItem(item.ID) != null)
                {
                    if (publishedState == PublishedState.NotPublished)
                    {
                        publishedState = PublishedState.Published;
                    }
                }
                else
                {
                    if (publishedState == PublishedState.Published)
                    {
                        publishedState = PublishedState.SemiPublished;
                    }
                }
            }

            // Don't display an icon for published pages
            if (publishedState == PublishedState.Published)
            {
                return null;
            }

            return GetGutterIconDescriptor(publishedState, item);
        }

        private GutterIconDescriptor GetGutterIconDescriptor(PublishedState publishedState, Item item)
        {
            GutterIconDescriptor gutterIconDescriptor;

            switch (publishedState)
            {
                case PublishedState.NotPublished:
                    gutterIconDescriptor = new GutterIconDescriptor()
                    {
                        Icon = Constants.PublicationStatusIcons.UnpublishedIcon,
                        Tooltip = Translate.Text(Constants.PublicationStatusIcons.UnpublishedTooltip),
                        Click = string.Format(Constants.PublicationStatusIcons.ClickAction, item.ID)
                    };
                    break;

                case PublishedState.SemiPublished:
                    gutterIconDescriptor = new GutterIconDescriptor()
                    {
                        Icon = Constants.PublicationStatusIcons.SemipublishedIcon,
                        Tooltip = Translate.Text(Constants.PublicationStatusIcons.SemipublishedTooltip),
                        Click = string.Format(Constants.PublicationStatusIcons.ClickAction, item.ID)
                    };
                    break;

                default:
                    gutterIconDescriptor = null;
                    break;
            }

            return gutterIconDescriptor;
        }
    }
}