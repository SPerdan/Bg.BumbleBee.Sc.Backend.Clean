using BG.Foundation.BumbleBeeScSettings.Attributes;
using BG.Foundation.BumbleBeeScSettings.Enums;
using BG.Foundation.BumbleBeeScSettings.Models;
using BG.Foundation.ContentImport.Models.Attributes;
using BG.Foundation.ContentImport.Validators;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.Globalization;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace BG.Foundation.ContentImport.Models
{
    [ExcludeFromCodeCoverage]
    public class PropertyItem : BaseItemModel
    {
        #region SitecoreFields

        [SitecoreFieldName(Name = "Site Code", Type = FieldTypes.SimpleText)]
        public string TargetFieldSiteCode => SourceFieldSiteCode;

        [SitecoreFieldName(Name = "Plot Code", Type = FieldTypes.SimpleText)]
        public string TargetFieldPlotCode => SourceFieldPlotCode;

        [SitecoreFieldName(Name = "Marketing Number", Type = FieldTypes.SimpleText)]
        public string TargetFieldMarketingNumber => SourceFieldBrochureNumber;

        [SitecoreFieldName(Name = "Brochure Articles", Type = FieldTypes.MultiList)]
        public IEnumerable<ID> TargetFieldBrochureArticleIds => BrochureArticleItems != null && BrochureArticleItems.Any() ? 
                                                                        BrochureArticleItems.Where(x => !ID.IsNullOrEmpty(x.Value)).Select(x => x.Value) : null;

        [SitecoreFieldName(Name = "MarketingMediaCards", Type = FieldTypes.MultiList)]
        public IEnumerable<ID> TargetFieldMarketingMediaIds => MarketingMediaItems != null && MarketingMediaItems.Any() ?
                                                                MarketingMediaItems.Where(x => !ID.IsNullOrEmpty(x.Value)).Select(x => x.Value) : null;

        [SitecoreFieldName(Name = "Text Content", Type = FieldTypes.RichText)]
        public string TargetFieldTextContent =>
            $"{SourceFieldBodyText}<ul>{SourceFieldBodyBulletPoints?.Split('\n').AsEnumerable().Aggregate("", (current, listItem) => current + $"<li>{listItem}</li>")}</ul>";

        [Required(ErrorMessage = "Header Media with provided key doesn't exist in sitecore.")]
        [SitecoreFieldName(Name = "Image", Type = FieldTypes.Image)]
        public ID TargetFieldHeaderMediaItemId { get; set; }

        public Language Language => Language.TryParse(SourceLanguage, out var language) ? language : Language.Parse("en");
        
        #endregion


        #region Import Fields

        [Required(ErrorMessage = "Please provide <b>Site Code</b>")]
        [ImportFieldName(Name = "SiteCode")]
        public string SourceFieldSiteCode { get; set; }

        [Required(ErrorMessage = "Please provide <b>Finance Plot Number</b>")]
        [ImportFieldName(Name = "FinancePlotNumber")]
        public string SourceFieldPlotCode { get; set; }

        [Required(ErrorMessage = "Please provide <b>Marketing Plot Number</b>")]
        [ImportFieldName(Name = "MarketingPlotNumber")]
        public string SourceFieldBrochureNumber { get; set; }

        [Required(ErrorMessage = "Please provide <b>Body Text</b>")]
        [ImportFieldName(Name = "BodyText")]
        public string SourceFieldBodyText { get; set; }

        [Required(ErrorMessage = "Please provide <b>Body Bullet Points</b>")]
        [ImportFieldName(Name = "BodyBulletPoints")]
        public string SourceFieldBodyBulletPoints { get; set; }

        [Required(ErrorMessage = "Please provide <b>Header Media Item</b>")]
        [ImportFieldName(Name = "HeaderMediaItem")]
        public string SourceFieldHeaderMediaItem { get; set; }

        [Required(ErrorMessage = "Please provide <b>Development Article Id</b>")]
        [ImportFieldName(Name = "DevelopmentArticleId")]
        public string SourceFieldDevelopmentArticleId { get; set; }

        // Optional Fields
        [ImportFieldName(Name = "BrochureArticles")]
        public string SourceFieldBrochureArticles { get; set; }

        [ImportFieldName(Name = "MarketingMediaItems")]
        public string SourceFieldMarketingMediaItems { get; set; }

        [ValidateSitecoreLanguage(ErrorMessage = "Language not available")]
        [ImportFieldName(Name = "Language")]
        public string SourceLanguage { get; set; }

        #endregion


        #region OtherFields

        [ValidateDictionaryOfItems(ErrorMessageTemplate = "Brochure article with the ID {0} doesn't exist in sitecore.")]
        public Dictionary<string, ID> BrochureArticleItems { get; set; }

        [ValidateDictionaryOfItems(ErrorMessageTemplate = "Marketing Media Item with the ID {0} doesn't exist in sitecore.")]
        public Dictionary<string, ID> MarketingMediaItems { get; set; }

        [Required(ErrorMessage = "Development for this property doesn't exist.")]
        public Item ParentItem { get; set; }

        public override string ItemName => $"Property-{TargetFieldPlotCode}-{TargetFieldMarketingNumber}-{TargetFieldSiteCode}";

        public override ID TemplateId => Templates.PropertyPage.Id;

        public string DevelopmentName { get; set; }

        #endregion
    }
}