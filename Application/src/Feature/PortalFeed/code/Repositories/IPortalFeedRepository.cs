using BG.Feature.PortalFeed.Models;
using System.Collections.Generic;

namespace BG.Feature.PortalFeed.Repositories
{
    public interface IPortalFeedRepository
    {
        List<FtpClientInfo> GetFtpClients();
    }
}