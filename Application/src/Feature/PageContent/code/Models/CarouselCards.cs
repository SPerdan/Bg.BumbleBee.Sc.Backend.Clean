using Sitecore.Data.Items;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.PageContent.Models
{
    [ExcludeFromCodeCoverage]
    public class CarouselCards
    {
        public CarouselCards()
        {
            SelectedCards = new List<Item>();
        }

        public IEnumerable<Item> SelectedCards { get; set; }
    }
}