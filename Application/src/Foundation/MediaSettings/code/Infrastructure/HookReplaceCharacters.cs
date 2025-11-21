using Sitecore.Events.Hooks;
using Sitecore.Resources.Media;

namespace BG.Foundation.MediaSettings.Infrastructure
{
    public class HookReplaceCharacters : IHook
    {
        public void Initialize()
        {
            MediaManager.Creator = new CustomMediaCreator();
        }
    }
}