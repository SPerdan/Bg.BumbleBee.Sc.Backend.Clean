using Sitecore;
using Sitecore.Data;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using System.IO;
using System.Web;

namespace BG.Feature.Navigation.Tests.Helpers
{
    public static class NavigationHelper
    {
        public static ID SetSubMenuSettingPath(Db _db)
        {
            ID settingsItemId = new ID();
            var dbItem = new DbItem("BGTenant", new ID())
            {
                new DbItem("GroupWebsite", new ID())
                {
                    new DbItem("Home", new ID())
                    {
                        new DbItem("SiteSettings", new ID())
                        {
                            new DbItem("NavigationSettings", new ID())
                            {
                                new DbItem("DevelopmentsMenus", new ID())
                                {
                                    new DbItem("CommercialUnitsMenu",settingsItemId)
                                }
                            }
                        }
                    }
                }
            };
            _db.Add(dbItem);
            return settingsItemId;
        }

        public static Item SetDevelopmentItem(Db _db)
        {
            ID developmentItemId = ID.NewID;

            var dbDataSourceItem = new DbItem("Development Item", developmentItemId)
            {
                new DbField("BackupNo", Templates.CallTracking.Fields.PhoneNumber)
                {
                    Value = "222"
                }
            };

            _db.Add(dbDataSourceItem);

            var dataSourceItem = _db.GetItem(dbDataSourceItem.ID);

            return dataSourceItem;
        }

        public static string SetLayout(Db _db)
        {
            // Arrange
            var deviceId = new ID();
            var layoutId = new ID();

            // set Layout
            var layoutItem = new DbItem("Layout", ItemIDs.LayoutRoot, TemplateIDs.MainSection)
            {
                ParentID = ItemIDs.RootID,
                Children =
                {
                    new DbItem("Devices", ItemIDs.DevicesRoot, TemplateIDs.Node)
                    {
                        new DbItem("Default", deviceId, TemplateIDs.Device)
                        {
                            {DeviceFieldIDs.Default, "1"}
                        }
                    },
                    new DbItem("Layouts", ItemIDs.Layouts, TemplateIDs.Node)
                    {
                        new DbItem("Default", layoutId, TemplateIDs.Layout)
                    }
                }
            };

            // add layout in db
            _db.Add(layoutItem);

            // mock layout field
            var templateLayout = $@" <r xmlns:xsd=""http://www.w3.org/2001/XMLSchema""><d id=""{deviceId}"" l=""{layoutId}"" /></r>";

            var renderingItemId = new ID();
            var renderingUniqueItemId = new ID();

            var itemDelta = $@" <r xmlns:p=""p"" xmlns:s=""s"" p:p=""1""><d id=""{deviceId}"">
                        <r uid=""{renderingUniqueItemId}"" s:id=""{renderingItemId}"" s:ph=""Main"" /></d></r>";

            var layout = XmlDeltas.ApplyDelta(templateLayout, itemDelta);

            Context.Device = _db.GetItem(deviceId);

            return layout;
        }

        public static void SetQueryStringOnFakeRequest(string developmentId)
        {
            var queryString = "developmentId=" + developmentId;

            HttpContext.Current = new HttpContext(
                new HttpRequest("", "http://tempuri.org", queryString),
                new HttpResponse(new StringWriter())
            );
        }
    }
}
