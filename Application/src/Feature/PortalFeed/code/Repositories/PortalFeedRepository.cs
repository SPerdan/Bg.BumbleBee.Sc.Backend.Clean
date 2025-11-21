using BG.Feature.PortalFeed.Models;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.Configuration;
using Sitecore.Data;
using Sitecore.Data.Items;
using System.Collections.Generic;
using System.Linq;

namespace BG.Feature.PortalFeed.Repositories
{
    public class PortalFeedRepository : IPortalFeedRepository
    {
        public List<FtpClientInfo> GetFtpClients()
        {
            var data = new List<FtpClientInfo>();

            var ftpClientsPath = Settings.GetSetting(Constants.SettingsItems.FtpClientsPath);
            var ftpClientsFolder = ItemExtensions.GetItemByPath(ftpClientsPath);
            if (ftpClientsFolder == null)
            {
                return data;
            }

            var ftpClientsItems = ftpClientsFolder.GetChildren().Where(x => x.TemplateID == Templates.FtpClientItem.ID).ToList();
            if (!ftpClientsItems.Any())
            {
                return data;
            }

            data = ftpClientsItems.Select(client => new FtpClientInfo
            {
                HostName = client[Templates.FtpClientItem.Fields.Host],
                UserName = client[Templates.FtpClientItem.Fields.UserName],
                Password = client[Templates.FtpClientItem.Fields.Password],
                UploadPath = client[Templates.FtpClientItem.Fields.UploadPath],
                Secured = GetCheckBoxValue(client, Templates.FtpClientItem.Fields.Secured),
                DebugMode = GetCheckBoxValue(client,Templates.FtpClientItem.Fields.DebugMode),
                ItemName = client.Name
            }).ToList();

            return data;
        }
             
        private static bool GetCheckBoxValue(BaseItem client, ID fieldID)
        {
            Sitecore.Data.Fields.CheckboxField checkboxField = client.Fields[fieldID];
            return checkboxField != null && checkboxField.Checked;
        }
    }
}