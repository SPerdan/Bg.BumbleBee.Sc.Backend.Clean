using Sitecore.Data.Fields;

namespace BG.Feature.Developments.Models
{
    public class OwnNewFormModel
    {
        public string Header { get; set; }
        public ImageField Image { get; set; }
        public string Description { get; set; }
        public string ButtonText { get; set; }
        public string FormRenderingId { get; set; }
        public string FormDataSourceId { get; set; }
    }
}