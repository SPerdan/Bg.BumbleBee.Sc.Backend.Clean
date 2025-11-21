using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHomePlus.Models
{
    [ExcludeFromCodeCoverage]
    public static class BuyingProcessStage
    {
        public static readonly string Completed = "stagecomplete";
        public static readonly string Current = "currentstage active";
        public static readonly string NotCompleted = "stagenotcomplete";
    }
}