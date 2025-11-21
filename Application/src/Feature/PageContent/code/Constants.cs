using Sitecore.Data;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.PageContent
{
    [ExcludeFromCodeCoverage]

    public static class Constants
    {
        /// <summary>
        /// Key string for all carousel dictionary items.
        /// </summary>
        public static readonly string ImageCarouselDictionaryKey = "ImageCarousel";
        public static readonly string ImageCarouselCaptionButtonDictionaryKey = $"{ImageCarouselDictionaryKey}/CaptionButton";

        public static class PageContent
        {
            public const string EventsPath = "/Home/Data/PageContent/Events";
            public const string EventDateTimeFormat = "s";
            public const string DateFormat = "yyyy-MM-dd";
        }

        public static class GenericNews
        {
            public static class Filters
            {
                public const string CategoryPath = "ItemsCategoryPath";
            }

            public const string DefaultNoOfItemsPerPage = "DefaultNoOfItemsPerPage";
        }

        public static class DisplaySizeSettings
        {
            public static class SharePrice
            {
                public const string DefaultWidth = "SharePriceDefaultWidth";
            }

            public static class Video
            {
                public const string DefaultHeight = "VideoDefaultHeight";
                public const string DefaultWidth = "VideoDefaultWidth";
            }

            public static class VirtualTour
            {
                public const string DefaultHeight = "VirtualTourDefaultHeight";
                public const string DefaultWidth = "VirtualTourDefaultWidth";
            }
        }

        public static class GdprFormFields
        {
            public static class FormFieldsNames
            {
                public const string EmailAddress = "EmailAddress";
                public const string ConfirmEmail = "ConfirmEmail";
                public const string AgreeTerms = "AgreeTerms";
                public const string ContactAboutNews = "ContactAboutNews";
                public const string ContactTypeList = "ContactTypeList";
                public const string ValueProperty = "Value";
            }
        }

        public static class ImageCarousel
        {
            public const string FindOutMoreIcon = "/Home/SiteSettings/GlobalSettings/Image Carousel/FindOutMoreIcon";
        }

        public static string HomeviewWidgetPath = "HomeviewWidgetPath";

        public static class SitecoreItems
        {
            public static ID PropertiesParagraphId = new ID("{A1706A96-500F-46D5-89EB-A7582CD4DDE3}");
        }
    }
}