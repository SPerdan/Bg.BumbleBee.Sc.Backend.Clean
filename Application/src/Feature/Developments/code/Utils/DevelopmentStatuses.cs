using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.Configuration;
using System.Collections.Generic;

namespace BG.Feature.Developments.Utils
{
    public static class DevelopmentStatuses
    {
        public static List<string> GetDevelopmentStatuses(string status)
        {
            var developmentStatuses = new List<string>();

            switch (status)
            {
                case Constants.DevelopmentsListStatus.Forthcoming:
                    developmentStatuses.Add(ItemExtensions.GetItemByPath(Settings.GetSetting(Constants.DevelopmentStatus.Forthcoming), false)?
                        .Fields[Templates.Status.Fields.Value]?.Value);
                    break;
                case Constants.DevelopmentsListStatus.Completed:
                    developmentStatuses.Add(ItemExtensions.GetItemByPath(Settings.GetSetting(Constants.DevelopmentStatus.Completed), false)?
                        .Fields[Templates.Status.Fields.Value]?.Value);
                    break;
                case Constants.DevelopmentsListStatus.AvailableForPortalFeed:
                    developmentStatuses.Add(ItemExtensions.GetItemByPath(Settings.GetSetting(Constants.DevelopmentStatus.Available), false)?
                        .Fields[Templates.Status.Fields.Value]?.Value);
                    break;
                case Constants.DevelopmentsListStatus.ReadyToMove:
                    developmentStatuses.Add(ItemExtensions.GetItemByPath(Settings.GetSetting(Constants.DevelopmentStatus.ReadyToMove), false)?
                        .Fields[Templates.Status.Fields.Value]?.Value);
                    break;
                case Constants.DevelopmentsListStatus.Default:
                    developmentStatuses.Add(ItemExtensions.GetItemByPath(Settings.GetSetting(Constants.DevelopmentStatus.Available), false)?
                        .Fields[Templates.Status.Fields.Value]?.Value);
                    developmentStatuses.Add(ItemExtensions.GetItemByPath(Settings.GetSetting(Constants.DevelopmentStatus.Forthcoming), false)?
                        .Fields[Templates.Status.Fields.Value]?.Value);
                    developmentStatuses.Add(ItemExtensions.GetItemByPath(Settings.GetSetting(Constants.DevelopmentStatus.ReadyToMove), false)?
                        .Fields[Templates.Status.Fields.Value]?.Value);
                    break;
                default:
                    if (!string.IsNullOrWhiteSpace(status))
                    {
                        developmentStatuses.Add(status);
                    }
                    break;
            }

            return developmentStatuses;
        }
    }
}