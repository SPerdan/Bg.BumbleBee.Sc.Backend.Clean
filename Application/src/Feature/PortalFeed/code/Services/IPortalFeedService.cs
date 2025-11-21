using BG.Feature.PortalFeed.Models;
using BG.Foundation.Forms.Utils;
using Sitecore.Data;
using System.Collections.Generic;

namespace BG.Feature.PortalFeed.Services
{
    public interface IPortalFeedService
    {
        bool UploadFiles(List<FileToUpload> files);

        bool CreateMediaZipFile(IList<PortalFeedMedia> mediaItems, Database db, string mediaZipFileFullPath);
    }
}