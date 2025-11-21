using BG.Foundation.Multisite.Infrastructure.Sites;
using Sitecore.Diagnostics;
using Sitecore.Events;
using Sitecore.IO;
using System;
using System.IO;
using BG.Foundation.MultiSite;

namespace BG.Foundation.Multisite.Infrastructure.Events
{
    public class FlushRemoteEventHandler
    {
        public virtual void OnFlushRemoteEvent(object sender, EventArgs args)
        {
            Assert.ArgumentNotNull(sender, nameof(sender));
            Assert.ArgumentNotNull(args, nameof(args));
            var restartServer = ((FlushRemoteEventArgs)args).RestartServer;
            MultiSitesManager.Flush();
            if (!restartServer)
                return;
            RestartServer();
        }

        protected void RestartServer()
        {
            new FileInfo(FileUtil.MapPath(Constants.Items.Webconfig)).LastWriteTimeUtc = DateTime.UtcNow;
        }

        public static void Run<TEvent>(TEvent @event) where TEvent : FlushRemoteEvent
        {
            Assert.ArgumentNotNull(@event, "@event");
            Log.Info("FlushRemoteEventHandler -> Run", typeof(FlushRemoteEventHandler));
            Event.RaiseEvent("multisite:flush:remote", (object)new FlushRemoteEventArgs(@event));
        }
    }
}