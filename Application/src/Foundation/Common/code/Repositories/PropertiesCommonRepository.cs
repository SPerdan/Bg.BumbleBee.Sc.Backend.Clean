using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.BumbleBeeScSettings.Repositories;
using BG.Foundation.Common.Helpers;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.Layouts;
using Sitecore.Rules.Actions;
using Sitecore.Rules.ConditionalRenderings;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BG.Foundation.Common.Repositories
{
    public class PropertiesCommonRepository : BaseSitecoreRepository, IPropertiesCommonRepository
    {
        public List<Item> GetPropertyHeader(Item page, bool log = false)
        {
            List<Item> values;
            values = GetPropertyHeaderFromSiteCodePlotCodeFolder(page, log);
            return values;
        }

        public List<Item> GetPersonalizedCarouselImageSlides(Item page)
        {
            List<Item> values;
            values = GetPersonalizedCarouselItemImageSlides(page);
            return values;
        }

        public Item GetPersonalizedVideo(Item page)
        {
            var videoHeaderRendering = GetItemRendering(page, SitecoreItems.Renderings.HeroVideoID);
            var personalized = IsPagePersonalized(page);
            if (personalized)
            {
                var personalizedItemid = GetPersonalizedConditionId(videoHeaderRendering);
                if (!string.IsNullOrEmpty(personalizedItemid) && ID.TryParse(personalizedItemid, out var id))
                {
                    return ItemExtensions.GetItemById(id);
                }
            }
            return null;
        }

        private bool IsPagePersonalized(Item page)
        {
            var renderings = page.GetItemRenderings();
            if (renderings == null)
            {
                return false;
            }
            var renderingWithPersonalization = Array.Find(renderings, r => r.Settings.Rules.Count > 0 && r.RenderingItem.Name == Constants.Personalization.VideoHeroComponent.RenderingItem);
            if (renderingWithPersonalization == null)
            {
                return false;
            }
            var rule = renderingWithPersonalization.Settings.Rules?.Rules?.First();
            if (rule != null)
            {
                var ruleContext = new ConditionalRenderingsRuleContext(renderings.ToList(), renderingWithPersonalization);
                return rule.Evaluate(ruleContext);
            }
            return false;
        }

        private string GetPersonalizedConditionId(RenderingReference renderingReference)
        {
            string value = null;
            var dataSource = renderingReference?.Settings?.Rules?.Rules?.ToList();
            if (dataSource != null)
            {
                var actions = dataSource[0].Actions;
                if (actions != null)
                {
                    var actionItem = (SetDataSourceAction<ConditionalRenderingsRuleContext>)actions[0];
                    if (actionItem != null)
                    {
                        value = actionItem.DataSource;
                    }
                }
            }
            return value;
        }

        private List<Item> GetPropertyHeaderFromSiteCodePlotCodeFolder(Item propertyPage, bool log = false)
        {
            List<Item> values = new List<Item>();

            foreach (var path in GetPaths(propertyPage))
            {
                values = GetPropertyHeaderFromSiteCodePlotCodeFolder(path);
                if (values.Any())
                {
                    if (log)
                    {
                        DeveloperLogHelper.Debug($"Property header image match for property id {propertyPage.ID} path {path}");
                    }
                    break;
                }
            }

            return values;
        }

        private List<Item> GetPropertyHeaderFromSiteCodePlotCodeFolder(string path)
        {
            var item = ItemExtensions.GetItemByPath(path, false);
            if (item != null && item.HasChildren)
            {
                if (item.HasChildren && item.Children.Any(a => a.TemplateID == Templates.VideoHeader.ID))
                {
                    var videoItem = item.Children.First(a => a.TemplateID == Templates.VideoHeader.ID);
                    var personalizedVideoItem = GetPersonalizedVideoHeader(videoItem);
                    if (personalizedVideoItem != null)
                    {
                        return new List<Item> { personalizedVideoItem };
                    }
                    return new List<Item> { item.Children.First(a => a.TemplateID == Templates.VideoHeader.ID) };
                }
                else if (item.HasChildren && item.Children.Any(a => a.TemplateID == Templates.ImageCarousel.ID))
                {
                    var carousel = item.Children.First(s => s.TemplateID == Templates.ImageCarousel.ID);
                    return GetPropertyHeaderImageCarouselSlides(carousel);
                }

            }
            return new List<Item>();
        }

        private Item GetPersonalizedVideoHeader(Item pageVideoHeaderItem)
        {
            var renderings = pageVideoHeaderItem.GetItemRenderings();
            if (renderings == null)
            {
                return null;
            }
            var renderingWithPersonalization = Array.Find(renderings, r => r.Settings.Rules.Count > 0 && r.RenderingItem.Name == Constants.Personalization.VideoHeroComponent.RenderingItem);
            if (renderingWithPersonalization == null)
            {
                return null;
            }
            var rule = renderingWithPersonalization.Settings.Rules?.Rules?.First();
            if (rule != null)
            {
                var ruleContext = new ConditionalRenderingsRuleContext(renderings.ToList(), renderingWithPersonalization);

                if (rule.Evaluate(ruleContext))
                {
                    var personalizedVideoItem = GetPersonalizedItemFromRuleActions(rule.Actions, Templates.VideoHeader.ID);
                    if (personalizedVideoItem != null)
                    {
                        return personalizedVideoItem;
                    }
                }
            }
            return null;
        }

        private List<Item> GetPropertyHeaderImageCarouselSlides(Item carousel)
        {
            string images;
            var personalized = GetPersonalizedCarouselItemImageSlides(carousel);
            if (personalized != null && personalized.Any())
            {
                return personalized;
            }
            images = carousel[Templates.ImageCarousel.Fields.ImageItems];
            return GetListOfImageSlides(images);
        }

        private List<Item> GetListOfImageSlides(string listOfImageSlideIds)
        {
            var returnValues = new List<Item>();
            if (!string.IsNullOrWhiteSpace(listOfImageSlideIds))
            {
                foreach (var imageSlideId in listOfImageSlideIds.Split('|'))
                {
                    if (ID.TryParse(imageSlideId, out var itemId))
                    {
                        var item = ItemExtensions.GetItemById(itemId);
                        if (item != null && item.TemplateID == Templates.ImageCarouselSlide.ID)
                        {
                            returnValues.Add(item);
                        }
                    }

                }
            }
            return returnValues;
        }

        private List<Item> GetPersonalizedCarouselItemImageSlides(Item item)
        {
            var emptyList = new List<Item>();
            var renderings = item.GetItemRenderings();
            if (renderings == null)
            {
                return emptyList;
            }

            var renderingWithPersonalization = Array.Find(renderings, r => r.Settings.Rules.Count > 0 && r.RenderingItem.Name == Constants.Personalization.MobileHeaderImageCarousel.RenderingItem);

            if (renderingWithPersonalization == null)
            {
                return emptyList;
            }

            var rule = renderingWithPersonalization.Settings.Rules?.Rules?.First();
            if (rule != null)
            {
                var ruleContext = new ConditionalRenderingsRuleContext(renderings.ToList(), renderingWithPersonalization);

                if (rule.Evaluate(ruleContext))
                {
                    var carousel = GetPersonalizedItemFromRuleActions(rule.Actions, Templates.ImageCarousel.ID);
                    if (carousel != null)
                    {
                        return GetListOfImageSlides(carousel[Templates.ImageCarousel.Fields.ImageItems]);
                    }
                }
            }
            return emptyList;
        }

        private Item GetPersonalizedItemFromRuleActions(List<RuleAction<ConditionalRenderingsRuleContext>> actions, ID itemTemplateId)
        {
            foreach (var action in actions)
            {
                var actionItem = (SetDataSourceAction<ConditionalRenderingsRuleContext>)action;
                if (actionItem != null && ID.TryParse(actionItem.DataSource, out var dataSource))
                {
                    var personalizedItem = ItemExtensions.GetItemById(dataSource);
                    if (personalizedItem != null && personalizedItem.TemplateID == itemTemplateId)
                    {
                        return personalizedItem;
                    }
                }
            }
            return null;
        }

        private List<string> GetPaths(Item propertyPage)
        {
            var plotCode = propertyPage[Templates.PropertyPage.Fields.PlotCode];
            var siteCode = propertyPage[Templates.PropertyPage.Fields.SiteCode];
            var rootPath = Sitecore.Configuration.Settings.GetSetting(Constants.SettingsItems.PropertyHeaderImageCarousel);
            string folder;
            List<string> paths = new List<string>();

            if (!string.IsNullOrWhiteSpace(rootPath))
            {

                if (!string.IsNullOrWhiteSpace(plotCode))
                {
                    folder = $"{rootPath}/{siteCode}/{plotCode}";
                    paths.Add(folder);
                }

                if (!string.IsNullOrWhiteSpace(siteCode))
                {
                    folder = $"{rootPath}/{siteCode}";
                    paths.Add(folder);
                }
            }

            return paths;
        }
        public List<Item> GetPortalFeedPropertyHeader(Item page)
        {
            List<Item> values = new List<Item>();

            foreach (var path in GetPaths(page))
            {
                values = GetPortalFeedPropertyHeader(path);
                if (values.Any())
                {
                    break;
                }
            }

            return values;
        }

        private List<Item> GetPortalFeedPropertyHeader(string path)
        {
            var item = ItemExtensions.GetItemByPath(path, false);
            if (item != null && item.HasChildren && item.Children.Any(a => a.TemplateID == Templates.ImageCarousel.ID))
            {
                var carousel = item.Children.First(s => s.TemplateID == Templates.ImageCarousel.ID);
                if (carousel != null)
                {
                    return GetListOfImageSlides(carousel[Templates.ImageCarousel.Fields.ImageItems]);
                }
            }
            return new List<Item>();
        }
    }
}