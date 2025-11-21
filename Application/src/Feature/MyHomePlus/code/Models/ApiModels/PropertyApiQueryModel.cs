using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHomePlus.Models.ApiModels
{
    [ExcludeFromCodeCoverage]
    public class PropertyApiQueryModel
    {
        [Required(ErrorMessage = "SiteCode query parameter is mandatory.")]
        public string SiteCode { get; set; }

        [Required(ErrorMessage = "PlotCode query parameter is mandatory.")]
        public string PlotCode { get; set; }

        public string Language { get; set; }
    }
}