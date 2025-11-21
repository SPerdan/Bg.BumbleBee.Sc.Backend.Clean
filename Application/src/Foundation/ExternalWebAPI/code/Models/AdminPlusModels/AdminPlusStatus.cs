using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.ExternalWebAPI.Models.AdminPlusModels
{
    [ExcludeFromCodeCoverage]
    public class AdminPlusStatus
    {
        public bool? Success { get; set; }
        public string Message { get; set; }
    }
}