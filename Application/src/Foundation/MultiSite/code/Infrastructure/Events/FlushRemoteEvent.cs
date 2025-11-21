using System.Runtime.Serialization;

namespace BG.Foundation.Multisite.Infrastructure.Events
{
    [DataContract]
    public class FlushRemoteEvent
    {
        public FlushRemoteEvent(bool restartServer)
        {
            RestartServer = restartServer;
        }

        [DataMember]
        public bool RestartServer { get; protected set; }
    }
}