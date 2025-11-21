using BG.Foundation.BumbleBeeScSettings.Models;

namespace BG.Feature.Developments.Models
{
    public class HomeviewsBanner
    {
        public string BannerText { get; set; }
        public Image LeftImage { get; set; }
        public Image RightImage { get; set; }
        public string RedirectUrl { get; set; }
    }
}