using BG.Feature.MyHomePlus.Models.ConstructionProgress;
using BG.Feature.MyHomePlus.Repositories;
using BG.Feature.MyHomePlus.Services;
using BG.Foundation.BumbleBeeScSettings.Models;
using BG.Foundation.Dictionary.Helpers;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using Xunit;

namespace BG.Feature.MyHomePlus.Tests.ServicesTests
{
    public class MhpConstructionProgressServiceTests
    {
        private readonly Db _db;
        private readonly IMhpRepository _substituteMhpRepository;
        private readonly IDictionaryExtensions _substituteDictionaryExtensions;

        public MhpConstructionProgressServiceTests()
        {
            _db = new Db();
            _substituteMhpRepository = Substitute.For<IMhpRepository>();
            _substituteDictionaryExtensions = Substitute.For<IDictionaryExtensions>();
        }

        [Fact]
        public void GetFilterValues_Default_ReturnsValues()
        {
            var model = new ConstructionProgressFilters
            {
                FilterType = 1,
                FilterValues = new List<Filter>
                {
                    new Filter
                    {
                        Text = "2021",
                        Value = "2021"
                    }
                }
            };
            _substituteMhpRepository.GetFiltersValues().ReturnsForAnyArgs(model);

            var constructionProgressService = new MhpConstructionProgressService(_substituteMhpRepository, _substituteDictionaryExtensions);
            var result = constructionProgressService.GetFilterValues();

            Assert.NotNull(result);
            Assert.Single(result.FilterValues);
        }

        [Fact]
        public void GetFilterValues_ThrowsException_ReturnsEmpty()
        {
            _substituteMhpRepository.GetFiltersValues().Throws(new Exception());

            var constructionProgressService = new MhpConstructionProgressService(_substituteMhpRepository, _substituteDictionaryExtensions);
            var result = constructionProgressService.GetFilterValues();

            Assert.NotNull(result);
            Assert.Null(result.FilterValues);
        }

        [Fact]
        public void GetArticles_Default_ReturnsValue()
        {
            var cpId = ID.NewID.ToString();
            var items = new List<ConstructionProgressArticle>
            {
                new ConstructionProgressArticle
                {
                    Title = "Article Title",
                    Description = "Short description",
                    Image = new Image
                    {
                        Alt = "alt image",
                        Path = "/mypath"
                    },
                    ViewButton = new ViewButton()
                    {
                        Name = "View",
                        Url = "/articleUrl",
                        Tooltip = "View"
                    }
                }
            };
            _substituteMhpRepository.GetArticles(1, "2021", cpId).Returns(items);

            var siteContext = SetFakeContext();
            SetDictionaryStructure();
            using (new SiteContextSwitcher(siteContext))
            {
                var constructionProgressService = new MhpConstructionProgressService(_substituteMhpRepository, _substituteDictionaryExtensions);
                var result = constructionProgressService.GetArticles(1, "2021", 3, cpId);

                Assert.NotNull(result);
                Assert.Single(result.Items);
            }
        }

        private void SetDictionaryStructure()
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

        private FakeSiteContext SetFakeContext()
        {
            return new FakeSiteContext(new StringDictionary()
            {
                ["rootPath"] = "/sitecore/content",
                ["database"] = "master",
                ["dictionaryPath"] = "/sitecore/content/BGTenant/GroupWebsite/Home/Data/Dictionary"
            });
        }

    }
}
