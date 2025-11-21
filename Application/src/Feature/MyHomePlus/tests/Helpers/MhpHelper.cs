using BG.Foundation.ExternalWebAPI.Models;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace BG.Feature.MyHomePlus.Tests.Helpers
{
    public static class MhpHelper
    {
        public static AdminPlusProperty MockedAdminPlusProperty(string categoryType)
        {
            const string propertyPlotCode = "p001";
            const string propertySiteCode = "a123";

            return new AdminPlusProperty()
            {
                Action = true,
                BuyingGuide = true,
                FillingCabinet = MockedAdminPlusFilingCabinets(categoryType),
                PlotCode = propertyPlotCode,
                OptionsAndChoicesDeadline = Convert.ToDateTime("1900-01-01T23:59:59Z"),
                LanguageCode = "en",
                LivingGuide = true,
                OptionsAndChoices = true,
                OptionsAndChoicesStatus = 0,
                SiteCode = propertySiteCode,
                UpgradeDeadline = Convert.ToDateTime("2021-03-16T23:59:59Z"),
                UpgradeStatus = 0,
                Upgrades = true
            };
        }

        private static List<AdminPlusFilingCabinet> MockedAdminPlusFilingCabinets(string categoryType)
        {
            var adminPlusFilingCabinets = new List<AdminPlusFilingCabinet>
            {
                ReservedAdminPlusFilingCabinet(),
                ExchangedAdminPlusFilingCabinet()
            };

            return adminPlusFilingCabinets.Where(q => q.Id.ToLower().Equals(categoryType.ToLower())).ToList();
        }

        public static AdminPlusFilingCabinet ReservedAdminPlusFilingCabinet()
        {
            return new AdminPlusFilingCabinet()
            {
                Id = "reserved",
                Title = "Reserved",
                Documents = new List<AdminPlusDocument>()
                {
                    new AdminPlusDocument()
                    {
                        Date = Convert.ToDateTime("2021-04-09T10:16:48+01:00").ToString("dd MMMM yyyy h:mm tt"),
                        DownloadUrl =
                            "https://www.berkeleygroup.co.uk/my-home-plus/property?propertyid=P0001&documentid=170204&categorycode=RESERVATIONTOEXCHANGE",
                        FileSize = "10MB",
                        Id = 124531,
                        Title = "Test document 1",
                        Type = "docx"
                    },
                    new AdminPlusDocument()
                    {
                        Date = Convert.ToDateTime("2021-04-06T11:27:17+01:00").ToString("dd MMMM yyyy h:mm tt"),
                        DownloadUrl =
                            "https://www.berkeleygroup.co.uk/my-home-plus/property?propertyid=P0001&documentid=170204&categorycode=RESERVATIONTOEXCHANGE",
                        FileSize = "10MB",
                        Id = 124494,
                        Title = "kv-header-image",
                        Type = "jpg"
                    },
                    new AdminPlusDocument()
                    {
                        Date = Convert.ToDateTime("2021-04-09T10:16:48+01:00").ToString("dd MMMM yyyy h:mm tt"),
                        DownloadUrl =
                            "https://www.berkeleygroup.co.uk/my-home-plus/property?propertyid=P0001&documentid=170204&categorycode=RESERVATIONTOEXCHANGE",
                        FileSize = "12MB",
                        Id = 124531,
                        Title = "Test document 2",
                        Type = "docx"
                    },
                    new AdminPlusDocument()
                    {
                        Date = Convert.ToDateTime("2021-04-09T10:16:48+01:00").ToString("dd MMMM yyyy h:mm tt"),
                        DownloadUrl =
                            "https://www.berkeleygroup.co.uk/my-home-plus/property?propertyid=P0001&documentid=170204&categorycode=RESERVATIONTOEXCHANGE",
                        FileSize = "100MB",
                        Id = 124531,
                        Title = "Test document 3",
                        Type = "docx"
                    },
                    new AdminPlusDocument()
                    {
                        Date = Convert.ToDateTime("2021-04-09T10:16:48+01:00").ToString("dd MMMM yyyy h:mm tt"),
                        DownloadUrl =
                            "https://www.berkeleygroup.co.uk/my-home-plus/property?propertyid=P0001&documentid=170204&categorycode=RESERVATIONTOEXCHANGE",
                        FileSize = "80MB",
                        Id = 124531,
                        Title = "Test document 4",
                        Type = "docx"
                    },
                }
            };
        }

        private static AdminPlusFilingCabinet ExchangedAdminPlusFilingCabinet()
        {
            return new AdminPlusFilingCabinet()
            {
                Id = "exchanged",
                Title = "exchanged",
                Documents = new List<AdminPlusDocument>()
                {
                    new AdminPlusDocument()
                    {
                        Date = Convert.ToDateTime("2020-10-12T16:21:05+01:00").ToString("dd MMMM yyyy h:mm tt"),
                        DownloadUrl =
                            "https://www.berkeleygroup.co.uk/my-home-plus/property?propertyid=P0001&documentid=111924&categorycode=EXCHANGETOCOMPLETION",
                        FileSize = "30MB",
                        Id = 124327,
                        Title = "A430-391_CobhamHouseUpgrades",
                        Type = "PDF"
                    },
                    new AdminPlusDocument()
                    {
                        Date = Convert.ToDateTime("2021-04-09T10:16:48+01:00").ToString("dd MMMM yyyy h:mm tt"),
                        DownloadUrl =
                            "https://www.berkeleygroup.co.uk/my-home-plus/property?propertyid=P0001&documentid=170204&categorycode=RESERVATIONTOEXCHANGE",
                        FileSize = "101MB",
                        Id = 124531,
                        Title = "Test document 10",
                        Type = "docx"
                    },
                }
            };
        }

        public static ContactInformation SetModel(bool setWrongDevId = false)
        {
            return new ContactInformation
            {
                UserProperties = new List<UserProperty>
                {
                    new UserProperty
                    {
                        DevelopmentId = setWrongDevId ? Guid.Empty : Guid.NewGuid(),
                        FinancePlotNumber = "P002",
                        MarketingPlotNumber = "MP002",
                        NoOfBedrooms = "2",
                        PurchaseStatus = 123432,
                        SiteCode = "A123"
                    }
                }
            };
        }

        public static void SetDictionaryStructure(Db _db)
        {
            var dbStructure =
                new DbItem("BGTenant", new ID())
                {
                    new DbItem("GroupWebsite", new ID())
                    {
                        new DbItem("Home", new ID())
                        {
                            new DbItem("Data", new ID())
                            {
                                new DbItem("Dictionary", new ID())
                            }
                        }
                    }
                };

            _db.Add(dbStructure);
        }

        public static FakeSiteContext SetFakeContext(string culture = "", string rootPath = "", bool enableWebEdit = false)
        {
            return new FakeSiteContext(new StringDictionary()
            {
                ["rootPath"] = !string.IsNullOrWhiteSpace(rootPath) ? rootPath : "/sitecore/content",
                ["database"] = "master",
                ["masterDatabase"] = "master",
                ["dictionaryPath"] = "/sitecore/content/BGTenant/GroupWebsite/Home/Data/Dictionary",
                ["name"] = "websiteName",
                ["culture"] = culture,
                ["enableWebEdit"] = enableWebEdit ? "true" : "false",
                ["enablePreview"] = "true"
            });
        }

        public static void SetFakeHttpContext(string queryString = "")
        {
            var httpRequest = new HttpRequest("", "http://tempuri.org", queryString)
            {
                Browser = new HttpBrowserCapabilities
                {
                    Capabilities = new Dictionary<string, string> { ["browser"] = "chrome" }
                }
            };
            var httpResponse = new HttpResponse(new StringWriter());

            var fakeContext = new HttpContext(httpRequest, httpResponse);

            HttpContext.Current = fakeContext;
        }
    }
}
