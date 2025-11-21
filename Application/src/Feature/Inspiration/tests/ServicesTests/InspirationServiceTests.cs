using BG.Feature.Inspiration.Models;
using BG.Feature.Inspiration.Repositories;
using BG.Feature.Inspiration.Tests.Helpers;
using BG.Feature.Inspiration.Tests.SearchBase;
using Newtonsoft.Json;
using NSubstitute;
using Sitecore.ContentSearch.Linq;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using Xunit;

namespace BG.Feature.Inspiration.Tests.InspirationServiceTests
{
    public class InspirationServiceTests : IDisposable
    {
        private readonly Db _db;
        private readonly IInspirationRepository _substituteInspirationRepository;

        private static readonly ID developmentId = new ID();
        private static readonly ID categoryId = new ID();

        public InspirationServiceTests()
        {
            _db = new Db();
            _db.Configuration.Settings["InspirationArticlesPerPageDefaultNumber"] = Constants.CodeSettings.DefaultNoOfArticlesPerPage;

            _substituteInspirationRepository = Substitute.For<IInspirationRepository>();

            _substituteInspirationRepository.GetFilters(Constants.SettingsItems.InspirationCategoriesFilterFolderPath, Templates.CommonFields.Fields.Text)
                .Returns(new List<InspirationFilter>());
            _substituteInspirationRepository.GetFullCategoriesFilter()
                .Returns(new Dictionary<string, List<InspirationFilter>>());
            _substituteInspirationRepository.GetInspirationFiltersTopMenuItems()
                .Returns(new InspirationFilters());
            _substituteInspirationRepository.GetInspirationFilter(Arg.Any<ID>())
                .Returns(new InspirationFilter());
            _substituteInspirationRepository.GetRefinedCategoriesFilter(Arg.Any<FacetCategory>())
                .Returns(new Dictionary<string, List<InspirationFilter>>());
            _substituteInspirationRepository.GetSelectedDevelopment(Arg.Any<string>())
                .Returns(string.Empty);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                _db?.Dispose();
            }
        }

        [Fact]
        public void PopulateFilters_NoFacets_ReturnsFilters()
        {
            // Arrange
            InspirationHelper.SetDictionaryStructure(_db);
            var siteContext = InspirationHelper.SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var query = new InspirationQuery
                {
                    Page = 1,
                    NoOfResults = 0,
                    NoOfItemsPerPage = 0,
                    SelectedDevelopment = "",
                    SelectedCategory = "",
                    QueryText = ""
                };
                var facets = new FacetResults();
                var items = InspirationHelper.GetItems(developmentId, categoryId);

                var inspirationService = new TestableInspirationService(_substituteInspirationRepository, items);

                // Act
                var result = inspirationService.PopulateFilters(query, facets);
                var expected = new InspirationFilters();

                expected.Developments.Add(new InspirationFilter
                {
                    FilterId = null,
                    FilterValue = null
                });
                expected.Categories.MenuGroups = new Dictionary<string, List<InspirationFilter>>();
                var resultJson = JsonConvert.SerializeObject(result);
                var expectedJson = JsonConvert.SerializeObject(expected);

                // Assert
                Assert.Equal(expectedJson, resultJson);
            }
        }

        [Fact]
        public void PopulateFilters_WithFacets_ReturnsFilters()
        {
            // Arrange
            InspirationHelper.SetDictionaryStructure(_db);
            var siteContext = InspirationHelper.SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var query = new InspirationQuery
                {
                    Page = 1,
                    NoOfResults = 0,
                    NoOfItemsPerPage = 0,
                    SelectedDevelopment = "",
                    SelectedCategory = "",
                    QueryText = ""
                };
                var facets = InspirationHelper.SetFacets(developmentId, categoryId);
                var items = InspirationHelper.GetItems(developmentId, categoryId);

                var inspirationService = new TestableInspirationService(_substituteInspirationRepository, items);

                // Act
                var result = inspirationService.PopulateFilters(query, facets);
                var expected = new InspirationFilters();

                expected.Developments.Add(new InspirationFilter
                {
                    FilterId = null,
                    FilterValue = null
                });
                expected.Categories.MenuGroups = new Dictionary<string, List<InspirationFilter>>();
                var resultJson = JsonConvert.SerializeObject(result);
                var expectedJson = JsonConvert.SerializeObject(expected);

                // Assert
                Assert.Equal(expectedJson, resultJson);
            }
        }

        [Fact]
        public void GetFullDevelopmentsFilter_Positive_ReturnsFilters()
        {
            // Arrange
            InspirationHelper.SetDictionaryStructure(_db);
            var siteContext = InspirationHelper.SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var items = InspirationHelper.GetItems(developmentId, categoryId);

                // Act
                var inspirationService = new TestableInspirationService(_substituteInspirationRepository, items);

                var result = inspirationService.GetFullDevelopmentsFilter();

                // Assert
                Assert.NotNull(result);
            }
        }

        [Theory]
        [MemberData(nameof(GetInspirationQuery))]
        public void SearchInspiration_Positive_ReturnsResults(InspirationQuery inspirationQuery)
        {
            // Arrange
            InspirationHelper.SetDictionaryStructure(_db);
            var siteContext = InspirationHelper.SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var items = InspirationHelper.GetItems(developmentId, categoryId);

                // Act
                var inspirationService = new TestableInspirationService(_substituteInspirationRepository, items);

                var result = inspirationService.SearchInspiration(inspirationQuery);

                // Assert
                Assert.NotNull(result);
            }
        }

        public static IEnumerable<object[]> GetInspirationQuery()
        {
            var data = new List<object[]>
            {
                new object[] { new InspirationQuery
                    {
                        NoOfResults = 3,
                        SelectedDevelopment = developmentId.ToString(),
                        SelectedCategory = Constants.AllFilters.AllCategories,
                        QueryText = ""
                    }
                },
                new object[] { new InspirationQuery
                    {
                        NoOfResults = 3,
                        SelectedDevelopment = Constants.AllFilters.AllDevelopments,
                        SelectedCategory = Constants.AllFilters.AllCategories,
                        QueryText = ""
                    }
                },
                new object[] { new InspirationQuery
                    {
                        NoOfResults = 3,
                        SelectedDevelopment = developmentId.ToString(),
                        SelectedCategory = Constants.AllFilters.AllCategories,
                        QueryText = "test"
                    }
                },
                new object[] { new InspirationQuery
                    {
                        NoOfResults = 3,
                        SelectedDevelopment = Constants.AllFilters.AllDevelopments,
                        SelectedCategory = categoryId.ToString(),
                        QueryText = ""
                    }
                },
                new object[] { new InspirationQuery
                    {
                        NoOfResults = 3,
                        SelectedDevelopment = developmentId.ToString(),
                        SelectedCategory = categoryId.ToString(),
                        QueryText = ""
                    }
                }
            };

            return data;
        }
    }
}