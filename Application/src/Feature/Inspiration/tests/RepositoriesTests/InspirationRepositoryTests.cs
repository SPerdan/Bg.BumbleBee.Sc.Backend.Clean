using BG.Feature.Inspiration.Models;
using BG.Feature.Inspiration.Repositories;
using BG.Feature.Inspiration.Tests.Helpers;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.Dictionary.Helpers;
using Newtonsoft.Json;
using NSubstitute;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using Xunit;

namespace BG.Feature.Inspiration.Tests.RepositoriesTests
{
    public class InspirationRepositoryTests : IDisposable
    {
        private Db _db { get; }

        private InspirationRepository _inspirationRepository { get; }

        public InspirationRepositoryTests()
        {
            _db = new Db();

            var substituteDictionaryExtensions = Substitute.For<IDictionaryExtensions>();
            substituteDictionaryExtensions.Dictionary(Arg.Any<string>(), Arg.Any<string>()).Returns("Test");
            var substituteMediaItemExtensions = Substitute.For<IMediaItemExtensions>();
            substituteMediaItemExtensions.GetImageUrl(Arg.Any<Item>(), Arg.Any<ID>()).Returns("Test");

            _inspirationRepository = new InspirationRepository(substituteDictionaryExtensions, substituteMediaItemExtensions);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            // clean up code
            _db.Dispose();
        }

        [Fact]
        public void GetInspirationFiltersTopMenuItems_Positive_ReturnsFilters()
        {
            // Arrange
            var dbFilterItem = InspirationHelper.SetAllFilters();
            _db.Add(dbFilterItem);

            _db.Configuration.Settings["InspirationAllFiltersFolderPath"] = "/Inspiration/AllFilters";

            var siteContext = InspirationHelper.SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _inspirationRepository.GetInspirationFiltersTopMenuItems();

                // Assert
                Assert.Single(result.Developments);
                Assert.Equal("1", result.Developments[0].FilterId);
                Assert.Equal("All Developments", result.Developments[0].FilterValue);

                Assert.Single(result.Categories.TopMenuItem);
                Assert.Equal("2", result.Categories.TopMenuItem[0].FilterId);
                Assert.Equal("All Categories", result.Categories.TopMenuItem[0].FilterValue);
            }
        }

        [Fact]
        public void GetInspirationFiltersTopMenuItems_Negative_ReturnsEmptyFilters()
        {
            // Arrange
            _db.Configuration.Settings["InspirationAllFiltersFolderPath"] = "/Inspiration/EmptyAllFilters";

            var siteContext = InspirationHelper.SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _inspirationRepository.GetInspirationFiltersTopMenuItems();
                var expected = new InspirationFilters();
                var resultJson = JsonConvert.SerializeObject(result);
                var expectedJson = JsonConvert.SerializeObject(expected);

                // Assert
                Assert.Equal(expectedJson, resultJson);
            }
        }

        [Fact]
        public void GetFullCategoriesFilter_Positive_ReturnsFilters()
        {
            // Arrange
            var catName = "Category Group One";
            InspirationHelper.SetCategoryGroups(_db, catName, new ID());

            _db.Configuration.Settings["InspirationCategoryGroupsFilterFolderPath"] = "/Inspiration/CategoryGroups";

            var siteContext = InspirationHelper.SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _inspirationRepository.GetFullCategoriesFilter();

                // Assert
                Assert.Equal(2, result[catName].Count);
            }
        }

        [Fact]
        public void GetFullCategoriesFilter_Negative_ReturnsEmptyFilters()
        {
            // Arrange
            _db.Configuration.Settings["InspirationCategoryGroupsFilterFolderPath"] = "/Inspiration/EmptyCategoryGroups";

            var siteContext = InspirationHelper.SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _inspirationRepository.GetFullCategoriesFilter();
                var expected = new Dictionary<string, List<InspirationFilter>>();
                var resultJson = JsonConvert.SerializeObject(result);
                var expectedJson = JsonConvert.SerializeObject(expected);

                // Assert
                Assert.Equal(expectedJson, resultJson);
            }
        }

        [Fact]
        public void GetFilters_Positive_ReturnsFilters()
        {
            // Arrange
            _db.Configuration.Settings["InspirationDevelopmentsFilterFolderPath"] = "/Inspiration/Developments";
            InspirationHelper.SetDevelopmentFilters(_db);

            var siteContext = InspirationHelper.SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _inspirationRepository.GetFilters("InspirationDevelopmentsFilterFolderPath", Templates.CommonFields.Fields.Text);

                // Assert
                Assert.Equal(2, result.Count);
            }
        }

        [Fact]
        public void GetFilters_Negative_ReturnsEmptyFilters()
        {
            // Arrange
            _db.Configuration.Settings["InspirationDevelopmentsFilterFolderPath"] = "/Inspiration/EmptyDevelopments";

            var siteContext = InspirationHelper.SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _inspirationRepository.GetFilters("InspirationDevelopmentsFilterFolderPath", Templates.CommonFields.Fields.Text);
                var expected = new List<InspirationFilter>();
                var resultJson = JsonConvert.SerializeObject(result);
                var expectedJson = JsonConvert.SerializeObject(expected);

                // Assert
                Assert.Equal(expectedJson, resultJson);
            }
        }

        [Fact]
        public void GetInspirationFilter_Positive_ReturnsFilters()
        {
            // Arrange
            var dbItemId = new ID();
            InspirationHelper.SetFilters(_db, dbItemId);

            var siteContext = InspirationHelper.SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _inspirationRepository.GetInspirationFilter(dbItemId);

                // Assert
                Assert.Equal(dbItemId.ToString(), result.FilterId);
            }
        }

        [Fact]
        public void GetInspirationFilter_Negative_ReturnsNull()
        {
            // Arrange
            var dbItemId = new ID();
            InspirationHelper.SetFilters(_db, dbItemId);

            var siteContext = InspirationHelper.SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _inspirationRepository.GetInspirationFilter(new ID("{00000000-0000-0000-0000-000000000001}"));

                // Assert
                Assert.Null(result);
            }
        }

        [Fact]
        public void GetInspirationItem_Positive_ReturnsItem()
        {
            // Arrange
            var dbItemId = new ID();
            InspirationHelper.SetInspirationItem(_db, dbItemId);

            var inspirationArticleItem = _db.GetItem(dbItemId);

            var substituteInspirationSearchResultItem = Substitute.For<IInspirationSearchResultItem>();
            substituteInspirationSearchResultItem.GetItem().Returns(inspirationArticleItem);
            substituteInspirationSearchResultItem.UpdatedDate.Returns(DateTime.Now);

            var siteContext = InspirationHelper.SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _inspirationRepository.GetInspirationItem(substituteInspirationSearchResultItem);

                // Assert
                Assert.NotNull(result);
            }
        }

        [Fact]
        public void GetInspirationItem_Negative_ReturnsNull()
        {
            // Arrange
            var dbItemId = new ID();

            var inspirationArticleItem = _db.GetItem(dbItemId);

            var substituteInspirationSearchResultItem = Substitute.For<IInspirationSearchResultItem>();
            substituteInspirationSearchResultItem.GetItem().Returns(inspirationArticleItem);
            substituteInspirationSearchResultItem.UpdatedDate.Returns(DateTime.Now);

            var siteContext = InspirationHelper.SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _inspirationRepository.GetInspirationItem(substituteInspirationSearchResultItem);

                // Assert
                Assert.Null(result);
            }
        }

        [Fact]
        public void GetRefinedCategoriesFilter_Positive_ReturnsFilter()
        {
            // Arrange
            _db.Configuration.Settings["InspirationCategoryGroupsFilterFolderPath"] = "/Inspiration/CategoryGroups";
            var catID = new ID();
            InspirationHelper.SetCategoryGroups(_db, "Category Name", catID);

            var developmentId = new ID();
            var categoryId = catID;
            var facets = InspirationHelper.SetFacets(developmentId, categoryId);
            var facetsInspirationCategories = facets.Categories.Find(i => i.Name == Constants.FilterCategories.InspirationCategories);

            var siteContext = InspirationHelper.SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _inspirationRepository.GetRefinedCategoriesFilter(facetsInspirationCategories);

                // Assert
                Assert.Single(result.Keys);
                Assert.NotNull(result["Category Name"]);
            }
        }

        [Fact]
        public void GetRefinedCategoriesFilter_Negative_ReturnsEmpty()
        {
            // Arrange
            _db.Configuration.Settings["InspirationCategoryGroupsFilterFolderPath"] = "/Inspiration/CategoryGroups";
            var catID = new ID();
            InspirationHelper.SetCategoryGroups(_db, "Category Name", new ID());

            var developmentId = new ID();
            var categoryId = new ID();
            var facets = InspirationHelper.SetFacets(developmentId, categoryId);
            var facetsInspirationCategories = facets.Categories.Find(i => i.Name == Constants.FilterCategories.InspirationCategories);

            var siteContext = InspirationHelper.SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _inspirationRepository.GetRefinedCategoriesFilter(facetsInspirationCategories);
                var expected = new Dictionary<string, List<InspirationFilter>>();

                // Assert
                Assert.Equal(expected, result);
            }
        }

        [Fact]
        public void GetSelectedDevelopment_Positive_ReturnsDevelopmentId()
        {
            // Arrange
            _db.Configuration.Settings["InspirationDevelopmentsFilterFolderPath"] = "/Inspiration/Developments";
            InspirationHelper.SetDevelopmentFilters(_db);

            var devId = new ID("{00000000-0000-0000-0000-000000000002}");
            var dbDevelopmentItem = new DbItem("DevelopmentPageItem", devId, Templates.DevelopmentPage.ID)
            {
                new DbField("Page Title", Templates.CommonFields.Fields.PageTitle)
                {
                    Value = " Development Two - Page Title "
                }
            };
            _db.Add(dbDevelopmentItem);

            var siteContext = InspirationHelper.SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _inspirationRepository.GetSelectedDevelopment(_db.GetItem(dbDevelopmentItem.ID));
                bool resultIsAGuid = Guid.TryParse(result, out _);

                // Assert
                Assert.True(resultIsAGuid);
            }
        }

        [Fact]
        public void GetSelectedDevelopment_NoDevelopmentFound_ReturnsFilterIndexOne()
        {
            // Arrange
            _db.Configuration.Settings["InspirationDevelopmentsFilterFolderPath"] = "/Inspiration/Developments";
            InspirationHelper.SetDevelopmentFilters(_db);

            var devId = new ID();
            var dbDevelopmentItem = new DbItem("DevelopmentPageItem", devId, Templates.DevelopmentPage.ID)
            {
                new DbField("Page Title", Templates.CommonFields.Fields.PageTitle)
                {
                    Value = " A Development - Page Title "
                }
            };
            _db.Add(dbDevelopmentItem);

            var siteContext = InspirationHelper.SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _inspirationRepository.GetSelectedDevelopment(_db.GetItem(dbDevelopmentItem.ID));

                // Assert
                Assert.Equal("1", result);
            }
        }

        [Fact]
        public void GetSelectedDevelopment_WrongTemplate_ReturnsFilterIndexOne()
        {
            // Arrange
            var dbNonDevelopmentItem = new DbItem("Item", new ID(), Templates.CommonFields.Fields.PageTitle);
            _db.Add(dbNonDevelopmentItem);

            var siteContext = InspirationHelper.SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _inspirationRepository.GetSelectedDevelopment(_db.GetItem(dbNonDevelopmentItem.ID));

                // Assert
                Assert.Equal("1", result);
            }
        }

        [Fact]
        public void GetSelectedDevelopment_EmptyPageTitle_ReturnsFilterIndexOne()
        {
            // Arrange
            var dbNonDevelopmentItem = new DbItem("DevelopmentPageItem", new ID(), Templates.DevelopmentPage.ID)
            {
                new DbField("Page Title", Templates.CommonFields.Fields.PageTitle)
                {
                    Value = " "
                }
            };
            _db.Add(dbNonDevelopmentItem);

            var siteContext = InspirationHelper.SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _inspirationRepository.GetSelectedDevelopment(_db.GetItem(dbNonDevelopmentItem.ID));

                // Assert
                Assert.Equal("1", result);
            }
        }
    }
}