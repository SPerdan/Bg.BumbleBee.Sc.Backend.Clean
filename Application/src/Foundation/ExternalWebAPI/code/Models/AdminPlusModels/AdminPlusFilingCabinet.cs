using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.ExternalWebAPI.Models.AdminPlusModels
{
    [ExcludeFromCodeCoverage]
    public class AdminPlusFilingCabinet
    {
        public string Title { get; set; }
        public string Id { get; set; }
        public List<AdminPlusDocument> Documents { get; set; }
    }
}