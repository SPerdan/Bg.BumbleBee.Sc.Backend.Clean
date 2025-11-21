using BG.Feature.Sitemap.Models;
using BG.Feature.Sitemap.Repositories;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.Data.Items;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml;

namespace BG.Feature.Sitemap.Services
{
    public class SitemapService : ISitemapService
    {
        private readonly ISitemapRepository _sitemapRepository;
        private readonly ISitemapSearchService _sitemapSearchService;

        public SitemapService(ISitemapRepository sitemapRepository, ISitemapSearchService sitemapSearchService)
        {
            _sitemapRepository = sitemapRepository;
            _sitemapSearchService = sitemapSearchService;
        }

        public string GetSitemapXml()
        {
            var currentRenderingItem = ItemExtensions.GetRenderingDataSourceItem();

            if (currentRenderingItem != null)
            {
                if (currentRenderingItem.TemplateID == Templates.SitemapItem.ID)
                {
                    var rootItem = _sitemapRepository.GetSitemapRootItem(currentRenderingItem);

                    if (rootItem != null)
                    {
                        var sitemapSearchResults = _sitemapSearchService.SearchSitemapItems(rootItem);
                        return GenerateSitemapXml(sitemapSearchResults);
                    }
                }

                if (currentRenderingItem.TemplateID == Templates.SitemapIndex.ID)
                {
                    var indexSitemapItems = _sitemapRepository.GetIndexSitemapItems(currentRenderingItem.Parent).ToList();

                    if (indexSitemapItems.Any())
                    {
                        return CreateIndexSitemap(indexSitemapItems);
                    }
                }
            }

            return string.Empty;
        }

        private static string GenerateSitemapXml(IEnumerable<SitemapResult> items)
        {
            var context = HttpContext.Current;

            context.Response.ClearHeaders();
            context.Response.ClearContent();
            context.Response.ContentType = Constants.XmlSettings.ContentType;

            var doc = new XmlDocument();

            var declarationNode = doc.CreateXmlDeclaration(Constants.XmlSettings.XmlVersion, Constants.XmlSettings.XmlEncoding, null);
            doc.AppendChild(declarationNode);

            var urlSetNode = doc.CreateElement(Constants.XmlSettings.UrlSet);

            var xmlnsAttr = doc.CreateAttribute(Constants.XmlSettings.XmlnsAttribute);
            xmlnsAttr.Value = Constants.XmlSettings.XmlnsAttributeValue;
            urlSetNode.Attributes.Append(xmlnsAttr);
            doc.AppendChild(urlSetNode);

            foreach (var item in items)
            {
                doc = CreateSitemapRecord(doc, item);
            }

            return doc.OuterXml;
        }

        private static XmlDocument CreateSitemapRecord(XmlDocument doc, SitemapResult item)
        {
            var domainUrl = ItemExtensions.GetDomainUrlFromRoot();

            var link = (string.IsNullOrWhiteSpace(domainUrl) ? string.Empty : domainUrl) + item.ItemUrl.Replace(Constants.GeneralSettings.WhiteSpaceCharacter, Constants.GeneralSettings.DashCharacter);
            var lastModified = HttpUtility.HtmlEncode(item.LastModified);
            var changeFrequency = item.ChangeFreq;
            var priorityVal = item.Priority;

            var urlSetNode = doc.LastChild;

            XmlNode url = doc.CreateElement(Constants.XmlSettings.UrlNode);
            urlSetNode.AppendChild(url);

            XmlNode loc = doc.CreateElement(Constants.XmlSettings.LocNode);
            url.AppendChild(loc);
            loc.AppendChild(doc.CreateTextNode(link));

            XmlNode lastMod = doc.CreateElement(Constants.XmlSettings.LastModNode);
            url.AppendChild(lastMod);
            lastMod.AppendChild(doc.CreateTextNode(lastModified));

            XmlNode changeFrq = doc.CreateElement(Constants.XmlSettings.ChangeFreqNode);
            url.AppendChild(changeFrq);
            changeFrq.AppendChild(doc.CreateTextNode(changeFrequency));

            XmlNode priority = doc.CreateElement(Constants.XmlSettings.PriorityNode);
            url.AppendChild(priority);
            priority.AppendChild(doc.CreateTextNode(priorityVal));

            return doc;
        }

        private static string CreateIndexSitemap(IEnumerable<Item> indexSitemapItems)
        {
            var context = HttpContext.Current;

            context.Response.ClearHeaders();
            context.Response.ClearContent();
            context.Response.ContentType = Constants.XmlSettings.ContentType;

            var doc = new XmlDocument();

            var declarationNode = doc.CreateXmlDeclaration(Constants.XmlSettings.XmlVersion, Constants.XmlSettings.XmlEncoding, null);
            doc.AppendChild(declarationNode);

            var sitemapindex = doc.CreateElement(Constants.XmlSettings.SitemapIndexElement);

            var xmlnsAttr = doc.CreateAttribute(Constants.XmlSettings.XmlnsAttribute);
            xmlnsAttr.Value = Constants.XmlSettings.XmlnsAttributeValue;
            sitemapindex.Attributes.Append(xmlnsAttr);
            doc.AppendChild(sitemapindex);

            var domainUrl = ItemExtensions.GetDomainUrlFromRoot();

            foreach (var item in indexSitemapItems)
            {
                var itemUrl = (string.IsNullOrWhiteSpace(domainUrl) ? string.Empty : domainUrl) + item.Url().Replace(Constants.GeneralSettings.WhiteSpaceCharacter, Constants.GeneralSettings.DashCharacter);
                var lastModified = HttpUtility.HtmlEncode(item.Statistics.Updated.ToLocalTime().ToString(Constants.GeneralSettings.StringFormat));

                var urlSetNode = doc.LastChild;

                XmlNode sitemap = doc.CreateElement(Constants.XmlSettings.SitemapNode);
                urlSetNode.AppendChild(sitemap);

                XmlNode loc = doc.CreateElement(Constants.XmlSettings.LocNode);
                sitemap.AppendChild(loc);
                loc.AppendChild(doc.CreateTextNode(itemUrl));

                XmlNode lastMod = doc.CreateElement(Constants.XmlSettings.LastModNode);
                sitemap.AppendChild(lastMod);
                lastMod.AppendChild(doc.CreateTextNode(lastModified));
            }

            return doc.OuterXml;
        }
    }
}