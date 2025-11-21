using BG.Feature.NewsAndInsights.Models;
using BG.Feature.NewsAndInsights.Services;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.BumbleBeeScSettings.Models;
using BG.Foundation.Dictionary.Helpers;
using Sitecore;
using Sitecore.Data;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;
using Sitecore.Links;
using Sitecore.Mvc.Presentation;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace BG.Feature.NewsAndInsights.Controllers
{
    public class DevelopmentNewsController : Controller
    {
        private readonly IDevelopmentNewsSearchService _developmentNewsSearchService;
        private readonly INewsService _newsService;
        private readonly IDictionaryExtensions _dictionaryExtensions;

        public DevelopmentNewsController(IDevelopmentNewsSearchService developmentNewsSearchService, INewsService newsService, IDictionaryExtensions dictionaryExtensions)
        {
            _developmentNewsSearchService = developmentNewsSearchService;
            _newsService = newsService;
            _dictionaryExtensions = dictionaryExtensions;
        }

        public ActionResult GetDevelopmentNews()
        {
            var selectedNews = _newsService.GetDevelopmentNews(Context.Item);
            var inspirationDevelopment = GetInspirationDevelopmentFilter();

            var newsQuery = new NewsQuery
            {
                SelectedNews = selectedNews,
                CurrentDevelopmentId = Context.Item.ID,
                InspirationDevelopment = inspirationDevelopment?.ID
            };

            var news = _developmentNewsSearchService.SearchDevelopmentNews(newsQuery)?.NewsItems?.ToList();

            var developmentLink = GetDevelopmentLink(news);
            var inspirationUrl = GetInspirationUrl(news, inspirationDevelopment != null ? inspirationDevelopment[Templates.DevelopmentsNewsFilter.Fields.Text] : null);

            var developmentName = Context.Item.Fields[Templates.Page.Fields.PageTitle.ToString()]?.Value;
            if (!string.IsNullOrEmpty(developmentName))
            {
                developmentName = developmentName.Replace(" ", "-").Replace("'", "").ToLower();
            }

            var model = new DevelopmentNewsModel
            {
                NewsItems = news ?? new List<NewsItem>()
            };

            var developmentLinkUrl = developmentLink?.TargetUrl + "?" + Constants.CodeSettings.URLParamNameSource + "=" + developmentName;

            if (developmentLink != null && !string.IsNullOrEmpty(developmentLinkUrl))
            {
                model.ViewAllLink.Add(developmentLinkUrl);
                model.ViewAllText.Add(developmentLink.Tooltip ?? string.Empty);
            }

            if (!string.IsNullOrEmpty(inspirationUrl))
            {
                model.ViewAllLink.Add(inspirationUrl);
                model.ViewAllText.Add(_dictionaryExtensions.Dictionary("/Inspiration/InspirationLinkText", "View all Lifestyle Inspiration"));
            }

            return View("~/Views/Feature/NewsAndInsights/DevelopmentNews.cshtml", model);
        }

        private LinkFieldModel GetDevelopmentLink(List<NewsItem> newsItems)
        {
            if (newsItems != null && newsItems.Exists(e => e.TemplateId == Templates.NewsArticle.ID))
            {
                return RenderingContext.CurrentOrNull?.Rendering.Item.GetLinkWithProperties(Foundation.BaseTemplates.Templates.Base.Link);
            }
            return null;
        }

        private string GetInspirationUrl(List<NewsItem> newsItems, string developmentName)
        {
            if (newsItems != null && newsItems.Exists(e => e.TemplateId == Templates.InspirationArticle.ID))
            {
                var berkeleyInspirationPageItem = ItemExtensions.GetItemById(Constants.BerkeleyInspirationPage.ID);
                if (berkeleyInspirationPageItem != null)
                {
                    var itemUrl = LinkManager.GetItemUrl(berkeleyInspirationPageItem);
                    if (!string.IsNullOrWhiteSpace(itemUrl) && !string.IsNullOrWhiteSpace(developmentName))
                    {
                        return $"{itemUrl}?development={developmentName}";
                    }
                }
            }
            return null;
        }

        private Item GetInspirationDevelopmentFilter()
        {
            var developments = ItemExtensions.GetItemByPath(Sitecore.Configuration.Settings.GetSetting(Constants.SettingsItems.InspirationDevelopmentsFilterFolderPath)).GetChildren();
            Item selectedValue = null;

            foreach (Item dev in developments)
            {
                ReferenceField field = dev.Fields[Templates.DevelopmentsNewsFilter.Fields.Development];
                ReferenceField fieldInspiration = dev.Fields[Templates.DevelopmentsInspirationFilter.Fields.Development];
                if (field.TargetID == Context.Item.ID || fieldInspiration.TargetID == Context.Item.ID)
                {
                    selectedValue = dev;
                    break;
                }
            }

            return selectedValue;
        }
    }
}