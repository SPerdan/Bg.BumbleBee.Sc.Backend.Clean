using Sitecore.Events;
using System;

namespace BG.Foundation.Multisite.Infrastructure.Events
{
    public class FlushRemoteEventArgs : EventArgs, IPassNativeEventArgs
    {
        public bool RestartServer { get; protected set; }

        public FlushRemoteEventArgs(FlushRemoteEvent @event)
        {
            RestartServer = @event.RestartServer;
        }
    }
}