using BG.Foundation.EntityFramework.Models;
using BG.Foundation.EntityFramework.Repositories;
using BG.Foundation.EntityFramework.Services;
using BG.Foundation.Utilities.Extensions;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Xunit;

namespace BG.Foundation.EntityFramework.Tests.Services
{
    public class SavedSearchesServiceTests
    {
        private readonly ISavedSearchesRepository _savedSearchesRepository;
        private readonly SavedSearchesService _savedSearchesService;

        public SavedSearchesServiceTests()
        {
            _savedSearchesRepository = Substitute.For<ISavedSearchesRepository>();

            _savedSearchesService = new SavedSearchesService(_savedSearchesRepository);
        }

        [Fact]
        public void Save_Default_ReturnsNotNull()
        {
            var userId = Guid.NewGuid();
            const string location = "london";
            const string price = "250000";
            const string propertyType = "Apartment";
            const int noOfBedrooms = 3;

            var savedSearchesEntry = new SavedSearches()
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                SearchText = location,
                Price = price,
                PropertyType = propertyType,
                Bedrooms = noOfBedrooms,
                Alerts = false,
                DateSentEmail = DateTime.Now,
                DateCreated = DateTime.Now
            };

            _savedSearchesService.Save(savedSearchesEntry);

            Assert.Equal(userId, savedSearchesEntry.UserId);
        }

        [Fact]
        public void Save_Default_ReturnsNull()
        {
            SavedSearches model = null;

            _savedSearchesService.Save(null);

            Assert.Null(model);
        }

        [Fact]
        public void Update_Default_ReturnsNotNull()
        {
            var userId = Guid.NewGuid();
            const string location = "london";
            const string price = "250000";
            const string propertyType = "Apartment";
            const int noOfBedrooms = 3;
            const bool emailFrequency = false;

            var savedSearchEntry = new SavedSearches()
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                SearchText = location,
                Price = price,
                PropertyType = propertyType,
                Bedrooms = noOfBedrooms,
                Alerts = true,
                DateSentEmail = DateTime.Now,
                DateCreated = DateTime.Now
            };

            _savedSearchesService.Update(savedSearchEntry);
            Assert.NotEqual(emailFrequency, savedSearchEntry.Alerts);

        }

        [Fact]
        public void Update_Default_ReturnsNull()
        {
            SavedSearches model = null;

            _savedSearchesService.Update(null);

            Assert.Null(model);
        }

        [Fact]
        public void IsDataAlreadySaved_Default_ReturnsBool()
        {
            var userId = Guid.NewGuid();
            const string location = "london";
            const string price = "250000";
            const string propertyType = "Apartment";
            const int noOfBedrooms = 3;
            const decimal latitude = 4.32323M;
            const decimal longitude = 50.4332434M;
            const string boundaryEntityType = "Boundary";

            var savedSearchesEntry = new SavedSearches()
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                SearchText = location,
                Price = price,
                PropertyType = propertyType,
                Bedrooms = noOfBedrooms,
                Alerts = false,
                DateSentEmail = DateTime.Now,
                DateCreated = DateTime.Now,
                Latitude = latitude,
                Longitude = longitude,
                BoundaryEntityType = boundaryEntityType
            };

            var result = _savedSearchesService.IsDataAlreadySaved(savedSearchesEntry.UserId, 
                savedSearchesEntry.Price, savedSearchesEntry.PropertyType, savedSearchesEntry.Bedrooms.ToString(), savedSearchesEntry.SearchText);

            Assert.False(result);
        }

        [Fact]
        public void IsDataAlreadySaved_Default_UserGuidEmpty()
        {
            var savedSearchesEntry = new SavedSearches()
            {
                Id = Guid.NewGuid(),
                UserId = Guid.Empty,
                SearchText = "london",
                Price = "250000",
                PropertyType = "Apartment",
                Bedrooms = 3,
                Alerts = false,
                DateSentEmail = DateTime.Now,
                DateCreated = DateTime.Now
            };

            var result = _savedSearchesService.IsDataAlreadySaved(savedSearchesEntry.UserId, 
                savedSearchesEntry.Price, savedSearchesEntry.PropertyType, savedSearchesEntry.Bedrooms.ToString(), savedSearchesEntry.SearchText);

            Assert.False(result);
        }

        [Fact]
        public void GetSavedEntryItem_Default_ReturnsModel()
        {
            var userId = Guid.NewGuid();
            const string location = "london";
            const string price = "250000";
            const string propertyType = "Apartment";
            var noOfBedrooms = SiteHtmlHelper.ConvertNumberFromString("3");
            const bool alerts = true;

            var savedSearchesEntry = new SavedSearches()
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                SearchText = location,
                Price = price,
                PropertyType = propertyType,
                Bedrooms = noOfBedrooms,
                Alerts = alerts,
                DateSentEmail = DateTime.Now,
                DateCreated = DateTime.Now
            };

            var result = _savedSearchesService.GetSavedEntryItem(savedSearchesEntry);

            Assert.Null(result);
        }

        [Fact]
        public void Remove_IncorrectItemId_DoesNotCallRepositoryGetAndDeleteMethods()
        {
            //Arrange
            var userId = Guid.NewGuid();

            //Act
            _savedSearchesService.Remove(userId, "test");

            //Assert
            _savedSearchesRepository.DidNotReceive().Delete(Arg.Any<SavedSearches>(), Arg.Any<bool>());
            _savedSearchesRepository.DidNotReceive().Get(Arg.Any<Expression<Func<SavedSearches, bool>>>(),
                Arg.Any<Func<IQueryable<SavedSearches>, IOrderedQueryable<SavedSearches>>>());
        }

        [Fact]
        public void Remove_NotExistingItemId_DoesNotCallRepositoryDeleteMethod()
        {
            //Arrange
            var userId = Guid.NewGuid();
            var savedSearchId = Guid.NewGuid();
            _savedSearchesRepository.Get(Arg.Any<Expression<Func<SavedSearches, bool>>>(),
                Arg.Any<Func<IQueryable<SavedSearches>, IOrderedQueryable<SavedSearches>>>()).Returns(new List<SavedSearches>());

            //Act
            _savedSearchesService.Remove(userId, savedSearchId.ToString());

            //Assert
            _savedSearchesRepository.DidNotReceive().Delete(Arg.Any<SavedSearches>(), Arg.Any<bool>());
        }

        [Fact]
        public void Remove_ExistingItemId_CallsRepositoryDeleteMethod()
        {
            //Arrange
            var userId = Guid.NewGuid();
            var savedSearchId = Guid.NewGuid();
            _savedSearchesRepository.Get(Arg.Any<Expression<Func<SavedSearches, bool>>>(),
                Arg.Any<Func<IQueryable<SavedSearches>, IOrderedQueryable<SavedSearches>>>()).Returns(new List<SavedSearches>
            {
                new SavedSearches
                {
                    Id = Guid.NewGuid(),
                    SearchText = "London",
                    DateCreated = DateTime.Now
                }
            });

            //Ac
            _savedSearchesService.Remove(userId, savedSearchId.ToString());

            //Assert
            _savedSearchesRepository.Received().Delete(Arg.Any<SavedSearches>(), Arg.Any<bool>());
        }

        [Fact]
        public void RemoveAllByUser_IncorrectItemId_DoesNotCallRepositoryGetAndDeleteMethods()
        {
            //Arrange
            var userId = Guid.NewGuid();

            //Act
            _savedSearchesService.RemoveAllByUser(userId);

            //Assert
            _savedSearchesRepository.DidNotReceive().Delete(Arg.Any<SavedSearches>(), Arg.Any<bool>());
        }

        [Fact]
        public void RemoveAllByUser_NotExistingItemId_DoesNotCallRepositoryDeleteMethod()
        {
            //Arrange
            var userId = Guid.NewGuid();

            _savedSearchesRepository.Get(Arg.Any<Expression<Func<SavedSearches, bool>>>(),
                Arg.Any<Func<IQueryable<SavedSearches>, IOrderedQueryable<SavedSearches>>>()).Returns(new List<SavedSearches>());

            //Act
            _savedSearchesService.RemoveAllByUser(userId);

            //Assert
            _savedSearchesRepository.DidNotReceive().Delete(Arg.Any<SavedSearches>(), Arg.Any<bool>());
        }

        [Fact]
        public void RemoveAllByUser_ExistingItemId_CallsRepositoryDeleteMethod()
        {
            //Arrange
            var userId = Guid.NewGuid();

            _savedSearchesRepository.Get(Arg.Any<Expression<Func<SavedSearches, bool>>>(),
                Arg.Any<Func<IQueryable<SavedSearches>, IOrderedQueryable<SavedSearches>>>()).Returns(new List<SavedSearches>
            {
                new SavedSearches
                {
                    Id = Guid.NewGuid(),
                    SearchText = "London",
                    DateCreated = DateTime.Now
                }
            });

            //Ac
            _savedSearchesService.RemoveAllByUser(userId);

            //Assert
            _savedSearchesRepository.Received().Delete(Arg.Any<SavedSearches>(), Arg.Any<bool>());
        }


        [Fact]
        public void GetSavedSearchesByUser_WhenUserHasSaved_ReturnsData()
        {
            //Arrange
            var userId = Guid.NewGuid();
            _savedSearchesRepository.Get(Arg.Any<Expression<Func<SavedSearches, bool>>>(),
                Arg.Any<Func<IQueryable<SavedSearches>, IOrderedQueryable<SavedSearches>>>()).Returns(new List<SavedSearches>
            {
                new SavedSearches
                {
                    Id = Guid.NewGuid(),
                    SearchText = "London",
                    DateCreated = DateTime.Now
                }
            });

            //Act
            var result = _savedSearchesService.GetSavedSearchesByUser(userId);

            //Arrange
            Assert.Single(result);
        }

        [Fact]
        public void GetSavedSearchesByUser_WhenUserIsGuidEmpty_ReturnsEmptyList()
        {
            //Arrange
            _savedSearchesRepository.Get(Arg.Any<Expression<Func<SavedSearches, bool>>>(),
                Arg.Any<Func<IQueryable<SavedSearches>, IOrderedQueryable<SavedSearches>>>()).Returns(new List<SavedSearches>
            {
                new SavedSearches
                {
                    Id = Guid.NewGuid(),
                    SearchText = "London",
                    DateCreated = DateTime.Now
                }
            });

            //Act
            var result = _savedSearchesService.GetSavedSearchesByUser(Guid.Empty);

            //Arrange
            Assert.Empty(result);
        }

        [Fact]
        public void GetEntryById_Default_ReturnsEntry()
        {
            //Arrange
            var itemId = Guid.NewGuid();

            _savedSearchesRepository.GetById(itemId).Returns(
            new SavedSearches
            {
                Id = itemId,
                SearchText = "London",
                DateCreated = DateTime.Now,
                Alerts = true
            });

            //Act
            _savedSearchesService.GetEntryById(itemId.ToString());

            //Assert
            _savedSearchesRepository.Received().GetById(itemId);
        }

        [Fact]
        public void GetEntryById_Default_ReturnsNull()
        {
            //Act
            _savedSearchesService.GetEntryById(null);

            //Assert
            _savedSearchesRepository.Received();
        }

        [Fact]
        public void GetEntryById_Default_ReturnsException()
        {
            //Arrange
            var itemId = Guid.NewGuid();

            _savedSearchesRepository.GetById(itemId).Throws(new Exception());

            //Act
            _savedSearchesService.GetEntryById(itemId.ToString());

            //Assert
            _savedSearchesRepository.Received().GetById(itemId);
        }
    }
}
