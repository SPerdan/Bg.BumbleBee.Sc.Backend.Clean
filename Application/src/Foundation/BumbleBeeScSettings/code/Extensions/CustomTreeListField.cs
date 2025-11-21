using BG.Foundation.BumbleBeeScSettings.Utils;
using Sitecore.Data.Items;
using Sitecore.Diagnostics;
using Sitecore.Shell.Applications.ContentEditor;
using System;

namespace BG.Foundation.BumbleBeeScSettings.Extensions
{
    public class CustomTreeListField : TreeList
    {
        private string _dataSource = string.Empty;
        private readonly ICustomLookupSources _customLookupSources;

        public CustomTreeListField() { _customLookupSources = new CustomLookupSources();}

        public CustomTreeListField(ICustomLookupSources customLookupSources)
        {
            _customLookupSources = customLookupSources;
        }

        public override string DataSource
        {
            get
            {
                if (!_dataSource.StartsWith("query:"))
                {
                    return _dataSource;
                }

                if (Sitecore.Context.ContentDatabase == null || ItemID == null)
                {
                    return null;
                }

                var current = Sitecore.Context.ContentDatabase.GetItem(ItemID);

                Item obj = null;
                try
                {
                    obj = _customLookupSources.GetItem(current, _dataSource);
                }
                catch (Exception ex)
                {
                    Log.Error("Treelist field failed to execute query.", ex, this);
                }

                return obj?.Paths.FullPath;
            }

            set => _dataSource = value;
        }
    }
}