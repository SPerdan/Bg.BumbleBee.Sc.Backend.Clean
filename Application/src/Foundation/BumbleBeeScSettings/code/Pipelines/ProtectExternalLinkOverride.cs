using Sitecore.Configuration;
using Sitecore.Resources.Media;
using Sitecore.Shell.Controls.RichTextEditor.Pipelines.SaveRichTextContent;
using Sitecore.Web;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace BG.Foundation.BumbleBeeScSettings.Pipelines
{
    /// <summary>
    /// Protect external reference link anchor tag from security vulnerability
    /// </summary>
    public class ProtectExternalLinkOverride
    {
        private const string HrefRegex = "href[ ]*=[ ]*[\"']([\\w:\\/\\.\\~\\-\\?\\&\\=\\;]+)[\"]";
        private const string ATagRegex = "(i?)<a([^>]+)>(.+?)<\\/a>";
        private const string RelAttrValueNoopener = "noopener";
        private const string RelAttrValueNoreferrer = "noreferrer";
        private const string RelGroupName = "relValue";
        private const string RelAttributeRegex = "\\srel=\"(?<relValue>.*?)\"";
        private const string ProtectionTag = " rel=\"noopener noreferrer\"";
        private const string Comma = ",";
        private const string Space = " ";

        /// <summary>Process</summary>
        /// <param name="args"></param>
        public void Process(SaveRichTextContentArgs args)
        {
            if (string.IsNullOrEmpty(args.Content) || !Settings.ProtectExternalLinksWithBlankTarget)
            {
                return;
            }

            foreach (Match match in this.GetATagMatchCollection(args).Cast<Match>().Distinct<Match>())
            {
                if (match.Success)
                {
                    string str = match.Value;
                    if (!string.IsNullOrEmpty(str) && str.Contains("_blank") && !this.IsInternalLink(str))
                    {
                        string newValue = this.ExtendATagWithRelAttribute(str);
                        args.Content = args.Content.Replace(str, newValue);
                    }
                }
            }
        }

        /// <summary>Get the matches of Html A tag</summary>
        /// <param name="args"></param>
        /// <returns></returns>
        public virtual MatchCollection GetATagMatchCollection(SaveRichTextContentArgs args) => new Regex(ATagRegex, RegexOptions.ECMAScript).Matches(args.Content, 0);

        /// <summary>Is Internal Link</summary>
        /// <param name="html"></param>
        /// <returns></returns>
        public virtual bool IsInternalLink(string html)
        {
            string hrefValue = this.GetHref(html);
            if (this.GetMediaPrefixes().Any<string>((Func<string, bool>)(m => hrefValue.StartsWith(m))) || hrefValue.StartsWith("~/link.aspx?") || hrefValue.StartsWith("/") || hrefValue.StartsWith("~") || hrefValue.StartsWith("-"))
            {
                return true;
            }
            string serverUrl = WebUtil.GetServerUrl(false);
            return !string.IsNullOrEmpty(serverUrl) && html.Contains(serverUrl);
        }

        /// <summary>Get Href from a tag / node</summary>
        /// <param name="html"></param>
        /// <returns></returns>
        public virtual string GetHref(string html)
        {
            Match match = new Regex(HrefRegex, RegexOptions.ECMAScript).Match(html);
            if (!match.Success || match.Groups.Count <= 0)
            {
                return string.Empty;
            }
            return match.Groups[1] == null ? match.Groups[0].Value : match.Groups[1].Value;
        }

        /// <summary>Get Media Prefixes</summary>
        /// <returns></returns>
        public virtual List<string> GetMediaPrefixes() => MediaManager.Config.MediaPrefixes;

        public virtual string ExtendATagWithRelAttribute(string link)
        {
            Regex regex = new Regex(RelAttributeRegex, RegexOptions.ECMAScript);
            MatchCollection matchCollection = regex.Matches(link);
            if (matchCollection.Count == 0)
            {
                return link.Insert(2, ProtectionTag);
            }

            // Remove multiple rel attribute entries
            link = regex.Replace(link, string.Empty, matchCollection.Count - 1);
            Match match = regex.Match(link);

            // Process rel attribute values
            var relAttribValues = match.Groups[RelGroupName].Value.Replace(Space, Comma).Split(new string[] { Comma }, StringSplitOptions.RemoveEmptyEntries).Distinct().ToList();

            if (!relAttribValues.Exists(x => x.Contains(RelAttrValueNoopener)))
            {
                relAttribValues.Add(RelAttrValueNoopener);
            }

            if (!relAttribValues.Exists(x => x.Contains(RelAttrValueNoreferrer)))
            {
                relAttribValues.Add(RelAttrValueNoreferrer);
            }

            var relAttribValuesClean = string.Join(Space, relAttribValues);

            link = link.Remove(match.Groups[RelGroupName].Index, match.Groups[RelGroupName].Length);
            link = link.Insert(match.Groups[RelGroupName].Index, relAttribValuesClean);

            return link;
        }
    }
}