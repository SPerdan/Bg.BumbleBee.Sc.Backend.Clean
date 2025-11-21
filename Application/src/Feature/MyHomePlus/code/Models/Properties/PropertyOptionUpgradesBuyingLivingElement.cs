using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHomePlus.Models.Properties
{
    [ExcludeFromCodeCoverage]
    public class OptionAndChoicesListElement
    {
        public bool ShowElement { get; set; }
        public string Title { get; set; }
        public string Text { get; set; }
        public string ButtonText { get; set; }
        public string Image { get; set; }
        public string Url { get; set; }
    }
}