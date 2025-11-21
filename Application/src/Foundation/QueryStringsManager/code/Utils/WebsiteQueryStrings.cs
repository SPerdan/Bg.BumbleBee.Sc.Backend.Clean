using System.ComponentModel;

namespace BG.Foundation.QueryStringsManager.Utils
{
    public enum WebsiteQueryStrings
    {
        [Description("developmentid")]
        DevelopmentId,

        [Description("developmentname")]
        DevelopmentName,

        [Description("propertyid")]
        PropertyId,

        [Description("sitecode")]
        SiteCode,

        [Description("plotcode")]
        PlotCode,

        [Description("plotnumber")]
        PlotNumber,

        [Description("sc_formmode")]
        FormMode,

        [Description("sc_itemid")]
        ItemId,

        [Description("sc_site")]
        SiteName,

        [Description("keyword")]
        GlobalSearchKeyword,

        [Description("fxb.FormItemId")]
        FormItemId,

        [Description("fxb.HtmlPrefix")]
        FormHtmlPrefix,

        //Developments Search Results parameters
        [Description("location")]
        SearchLocation,

        [Description("price")]
        SearchPrice,

        [Description("propertyType")]
        SearchPropertyType,

        [Description("bedrooms")]
        SearchNoOfBedrooms,

        [Description("isUpdate")]
        SearchIsUpdate,

        [Description("latitude")]
        SearchLatitude,

        [Description("longitude")]
        SearchLongitude,

        [Description("boundaryEntityType")]
        SearchBoundaryEntityType,

        // Return Url to which to send the user after Login
        [Description("returnUrl")]
        ReturnUrl,

        //mhp options and choices parameters
        [Description("schemeId")]
        SchemeId,

        [Description("language")]
        Language,

        [Description("isConfirmed")]
        IsConfirmed,

        [Description("pageMode")]
        PreviewDevice,

        [Description("settype")]
        SetType,

        [Description("setid")]
        SetId
    }
}