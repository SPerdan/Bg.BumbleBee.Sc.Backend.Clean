using Sitecore;
using Sitecore.Shell.Framework.Commands;
using Sitecore.Text;
using Sitecore.Web.UI.Sheer;

namespace BG.Foundation.Multisite.Infrastructure.Commands
{
    public class FlushCommand : Command
    {
        public override void Execute(CommandContext context)
        {
            SheerResponse.ShowModalDialog(new UrlString(UIUtil.GetUri("control:MultisitesManager.FlushSites")).ToString());
        }
    }
}