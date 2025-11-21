using BG.Foundation.BumbleBeeScSettings.Models.SearchHistory;
using BG.Foundation.BumbleBeeScSettings.Services;
using System;
using Xunit;

namespace BG.Foundation.BumbleBeeScSettings.Tests.ServicesTests
{
    public class BaseSearchHistoryServiceTests
    {
        private readonly BaseSearchHistoryService _baseSearchHistoryService;
        private const string SearchHistoryParamsValue = "i65W90xRtzLUUQ9OTSxKznBJLElVt1I3NFBwSU1OzU1KLVIwMjAyUIfJBxRlJoMUGBkYIAvmF6QWlVSGVBaA5NxyEkvgGpxSU4ry83OLgeLGcEGf/OTEksz8PKBgSWpxiXptLAA=";
        private const string Location = "Chelsea";

        public BaseSearchHistoryServiceTests()
        {
            _baseSearchHistoryService = new BaseSearchHistoryService();
        }

        [Fact]
        public void Load_Default_AddsValueInModel()
        {
            _baseSearchHistoryService.Load(out var model, SearchHistoryParamsValue, true);

            Assert.Single(model);
        }

        [Fact]
        public void Add_Default_AddsValueInModel()
        {
            var model = SetModel();
            var searchHistoryParams = new SearchHistoryParams
            {
                SearchBedrooms = "3",
                SearchDate = DateTime.Now.ToString("dd MMMM yyyy"),
                SearchLocation = Location,
                SearchPrice = "4500",
                SearchPropertyType = "Apartment"
            };

            _baseSearchHistoryService.Add(model, searchHistoryParams);

            Assert.Equal(15, model.Count);
            Assert.Equal(Location, model[0].SearchLocation);
        }

        [Fact]
        public void GetEncoded_Default_ReturnsValue()
        {
            var model = new SearchHistory
            {
                new SearchHistoryParams
                {
                    SearchBedrooms = "3",
                    SearchDate = DateTime.Now.ToString("dd MMMM yyyy"),
                    SearchLocation = Location,
                    SearchPrice = "4500",
                    SearchPropertyType = "Apartment"
                }
            };

            var result = _baseSearchHistoryService.GetEncoded(model);

            Assert.NotNull(result);
            Assert.NotEmpty(result);
        }

        private static SearchHistory SetModel()
        {
            var model = new SearchHistory();

            for (var i = 1; i <= 15; i++)
            {
                model.Add(new SearchHistoryParams
                {
                    Id = 1,
                    SearchBedrooms = "2",
                    SearchDate = DateTime.Now.ToString("dd MMMM yyyy"),
                    SearchLocation = "London",
                    SearchPrice = "2000",
                    SearchPropertyType = "Flat"
                });
            }

            return model;
        }
    }
}
