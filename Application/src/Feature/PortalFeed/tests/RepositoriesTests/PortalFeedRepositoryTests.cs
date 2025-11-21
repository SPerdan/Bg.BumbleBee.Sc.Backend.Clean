using BG.Feature.PortalFeed.Repositories;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using System.Linq;
using Xunit;

namespace BG.Feature.PortalFeed.Tests.RepositoriesTests
{
    public class PortalFeedRepositoryTests : IDisposable
    {
        private readonly Db _db;

        public PortalFeedRepositoryTests()
        {
            _db = new Db();
            _db.Configuration.Settings["FtpClientsPath"] = "/Home/SiteSettings/GlobalSettings/FtpClients";
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposing || _db == null)
            {
                return;
            }

            _db.Dispose();
        }

        [Fact]
        public void FtpClients_Default_ReturnsItems()
        {
            // Arrange & Create test items
            var siteContext = SetFakeContext();
            var dbItem1 = new DbItem("Ftp 1", ID.NewID, Templates.FtpClientItem.ID)
            {
                new DbField("Host", Templates.FtpClientItem.Fields.Host)
                {
                    Value = "ftp.test"
                },
                new DbField("UserName", Templates.FtpClientItem.Fields.UserName)
                {
                    Value = "ftp"
                },
                new DbField("Password", Templates.FtpClientItem.Fields.Password)
                {
                    Value = "123456"
                },
                new DbField("UploadPath", Templates.FtpClientItem.Fields.UploadPath)
                {
                    Value = string.Empty
                },
                new DbField("Secured", Templates.FtpClientItem.Fields.Secured)
                {
                    Value = "0"
                }
            };
            _db.Add(new DbItem("Home", ID.NewID)
            {
                new DbItem("SiteSettings", ID.NewID)
                {
                    new DbItem("GlobalSettings", ID.NewID)
                    {
                        new DbItem("FtpClients", ID.NewID) {dbItem1}
                    }
                }
            });

            var portalFeedRepository = new PortalFeedRepository();

            using (new SiteContextSwitcher(siteContext))
            {
                //Act
                var result = portalFeedRepository.GetFtpClients();

                // Assert - Compare first items as in this case we have Lists
                Assert.Equal("ftp.test", result.ToList()[0].HostName);
            }
        }

        [Fact]
        public void FtpClients_Default_ReturnsEmptyList()
        {
            // Arrange & Create test items
            var siteContext = SetFakeContext();
            _db.Add(new DbItem("Home", ID.NewID)
            {
                new DbItem("SiteSettings", ID.NewID)
                {
                    new DbItem("GlobalSettings", ID.NewID)
                    {
                        new DbItem("FtpClients", ID.NewID)
                    }
                }
            });

            var portalFeedRepository = new PortalFeedRepository();

            using (new SiteContextSwitcher(siteContext))
            {
                //Act
                var result = portalFeedRepository.GetFtpClients();

                // Assert - Compare first items as in this case we have Lists
                Assert.Empty(result);
            }
        }

        [Fact]
        public void FtpClients_Default_MissingEventsFolder()
        {
            // Arrange & Create test items
            var siteContext = SetFakeContext();
            _db.Add(new DbItem("Home", ID.NewID)
            {
                new DbItem("SiteSettings", ID.NewID)
                {
                    new DbItem("GlobalSettings", ID.NewID)
                }
            });

            var portalFeedRepository = new PortalFeedRepository();

            using (new SiteContextSwitcher(siteContext))
            {
                //Act
                var result = portalFeedRepository.GetFtpClients();

                // Assert - Compare first items as in this case we have Lists
                Assert.Empty(result);
            }
        }

        private static FakeSiteContext SetFakeContext()
        {
            return new FakeSiteContext(new StringDictionary
            {
                ["database"] = "master",
                ["rootPath"] = "/sitecore/content"
            });
        }
    }
}
