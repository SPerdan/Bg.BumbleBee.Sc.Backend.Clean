using BG.Foundation.BumbleBeeScSettings.Models;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models
{
    [ExcludeFromCodeCoverage]
    public class PropertyDescription
    {
        public string Title { get; set; }
        public string DevelopmentTitle { get; set; }
        public string Address { get; set; }
        public string Price { get; set; }
        public string LeftDescription { get; set; }
        public string RightDescription { get; set; }
        public IEnumerable<string> DynamicsInformationLabels { get; set; }
        public Button Anchor { get; set; }

        public PropertyDescription()
        {
            DynamicsInformationLabels = new List<string>();
            Anchor = new Button();
        }
    }
}