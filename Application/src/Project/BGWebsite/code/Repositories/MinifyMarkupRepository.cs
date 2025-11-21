using Sitecore.Data;
using System;
using System.Collections.Generic;

namespace BG.Project.BGWebsite.Repositories
{
    public static class MinifyMarkupRepository
    {
        public static List<string> GetMinificationExcludedUrlPaths()
        {
            var pathListItem = Sitecore.Context.Database.GetItem(new ID(Constants.SettingsItems.MinificationProcessControl.ExcludedUrlPaths));

            if (pathListItem != null)
            {
                var pathListValues = pathListItem.Fields[Constants.SettingsItems.SettingsItemField.Value]?.Value.Trim();

                if (!string.IsNullOrEmpty(pathListValues))
                {
                    return new List<string>(pathListValues.Split('|'));
                }
            }

            return new List<string>();
        }

        public static bool GetShouldMinificationProceed()
        {
            Boolean processOn = false;

            if (Sitecore.Context.Database != null)
            {
                var processStateItem = Sitecore.Context.Database.GetItem(new ID(Constants.SettingsItems.MinificationProcessControl.ProcessEnabled));

                if (processStateItem != null)
                {
                    var procesOnOff = processStateItem.Fields[Constants.SettingsItems.SettingsItemField.Value]?.Value.Trim();

                    if (!string.IsNullOrEmpty(procesOnOff))
                    {
                        Boolean.TryParse(procesOnOff, out processOn);
                        return processOn;
                    }
                }
            }

            return processOn;
        }
    }
}