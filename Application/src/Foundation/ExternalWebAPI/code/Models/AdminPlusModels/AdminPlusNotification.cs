using BG.Foundation.ExternalWebAPI.Models.Attributes;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.ExternalWebAPI.Models.AdminPlusModels
{
    [ExcludeFromCodeCoverage]
    public class AdminPlusNotification
    {
        public int Id { get; set; }
        public string Message { get; set; }
        [AdminPlusUrl]
        public string ActionUrl { get; set; }
        public bool Action { get; set; }
    }
}