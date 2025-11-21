using BG.Foundation.Multisite.Infrastructure.Events;
using Sitecore.Eventing;
using Sitecore.Pipelines;
using System;

namespace BG.Foundation.Multisite.Infrastructure.Pipelines
{
    public class FlushEventInitialization
    {
        public void Initialize(PipelineArgs args)
        {
            EventManager.Subscribe(new Action<FlushRemoteEvent>(FlushRemoteEventHandler.Run));
        }
    }
}