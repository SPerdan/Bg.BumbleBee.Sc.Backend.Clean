using Sitecore.Data.Fields;
using Sitecore.Data.Items;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models
{
    [ExcludeFromCodeCoverage]
    public class PropertyImageCarousel
    {
        public string Strapline { get; set; }

        public DevelopmentLogo DevelopmentLogo { get; set; }

        public IEnumerable<Item> ImageSlides { get; set; }

        public Item HeroVideo { get; set; }

        public bool UseGalleryMode { get; set; }

        public int TransitionInterval { get; set; }

        public bool UseDevelopmentThumbnail { get; set; }

        public ImageField DevelopmentThumbnail;

        public PropertyImageCarousel()
        {
            Strapline = string.Empty;
            DevelopmentLogo = new DevelopmentLogo();
            ImageSlides = new List<Item>();
        }
    }
}