using BG.Foundation.BumbleBeeScSettings.Models;
using BG.Foundation.JsonResults.Models.TableConfigurations;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHomePlus.Models.Properties
{
    [ExcludeFromCodeCoverage]
    public class PropertyData : TableFieldsData
    {
        public ViewButton Button { get; set; }
    }
}