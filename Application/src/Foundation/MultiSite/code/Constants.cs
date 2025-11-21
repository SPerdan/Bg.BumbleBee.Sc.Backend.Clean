using Sitecore.Publishing.Pipelines.Publish;

namespace BG.Foundation.MultiSite
{
    public static class Constants
    {
        public static class Items
        {
            public const string RenderingsDataSourcesFolder = "RenderingsDataSourcesFolder";
            public const string HomeItemDelimiter = "/Home/";
            public const string PublishTarget = "/Current_User/Publish/Targets";
            public const string MultiSitesContentDatabase = "MultiSitesContentDatabase";
            public const string Sites = "/sitecore/system/Sites";
            public const string Webconfig = "/web.config";
        }

        public static class Settings
        {
            public const string PreviewPrefix = "MultiSitesPreviewPrefix";
            public const string ExcludedSites = "ExcludedSites";
        }

        public static class KeyWords
        {
            public const string Settings = "Settings";
            public const string Flushing = "Flushing";
            public const string Flushed = "Flushed";
            public const string LastPage = "LastPage";
            public const string PublishingTarget = "PublishingTarget";
            public const string TargetDatabase = "Target database";
            public const string StartJob = "StartJob";
            public const string Input = "input";
            public const string Checkbox = "checkbox";
            public const string Checked = "checked";
            public const string CheckStatus = "CheckStatus";
            public const string Label = "label";
            public const string Type = "type";
            public const string For = "for";
            public const string Name = "name";
            public const string Site = "site";
            public const string Data = "Data";
            public const string Caching = "Caching";
            public const string Options = "Options";
            public const string Additional = "Additional";
            public const string SiteDefinitionTemplateName = "Site template";
            public const string SiteReferenceTemplateName = "Site link template";
            public const string StartItem = "startItem";
            public const string RootPath = "rootPath";
            public const string Value = "Value";
            public const string Lookup = "lookup";
            public const string Link = "link";
            public const string Mode = "mode";
            public const string Off = "off";
            public const string True = "true";
            public const string Iso = "Iso";
            public const string RegionalIsoCode = "Regional Iso Code";
            public const string Web = "web";
        }

        public static class Sites
        {
            public const string Website = "website";
            public const string Scheduler = "scheduler";
            public const string System = "system";
            public const string Publisher = "publisher";
        }

        public static class Fields
        {
            public const string DisablePreview = "disablePreview";
            public const string PreviewPrefix = "preview";
            public const string Name = "name";
            public const string Database = "database";
            public const string MasterDatabase = "master";
            public const string HostName = "hostName";
            public const string TargetHostName = "targetHostName";
            public const string PreviewHostName = "previewHostName";
            public const string HostNamePrefix = "preview.";
        }
    }
}