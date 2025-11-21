using BG.Foundation.EntityFramework.Models;
using BG.Foundation.EntityFramework.Repositories;
using BG.Foundation.EntityFramework.Services;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Xunit;

namespace BG.Foundation.EntityFramework.Tests.Services
{
    public class SavedFavoritesServiceTests
    {
        private readonly ISavedFavoritesRepository _savedFavoritesRepository;
        private readonly SavedFavoritesService _savedFavoritesService;

        public SavedFavoritesServiceTests()
        {
            _savedFavoritesRepository = Substitute.For<ISavedFavoritesRepository>();
            _savedFavoritesService = new SavedFavoritesService(_savedFavoritesRepository);
        }

        [Fact]
        public void Save_Default_ReturnsNotNull()
        {
            var userId = Guid.NewGuid();
            var developmentId = Guid.NewGuid().ToString("N");

            var savedFavoritesEntry = GetSavedFavorites(userId, developmentId, Guid.Empty.ToString(), Guid.Empty.ToString());

            _savedFavoritesService.Save(savedFavoritesEntry);

            Assert.Equal(developmentId, savedFavoritesEntry.DynamicsDevelopmentId);
            Assert.Equal(userId, savedFavoritesEntry.UserId);
        }

        [Fact]
        public void Save_DataAlreadySaved_ReturnsNull()
        {
            var userId = Guid.NewGuid();
            var developmentId = Guid.NewGuid().ToString("N");

            _savedFavoritesRepository.Any(x => x.UserId == userId
                                               && x.DynamicsDevelopmentId == developmentId).ReturnsForAnyArgs(true);

            var savedFavoritesEntry = GetSavedFavorites(userId, developmentId, string.Empty, string.Empty);

            _savedFavoritesService.Save(savedFavoritesEntry);

            _savedFavoritesRepository.DidNotReceive().Insert(savedFavoritesEntry, Arg.Any<bool>());
        }

        [Fact]
        public void Save_ThrowsException_ReturnsNull()
        {
            var userId = Guid.NewGuid();
            var developmentId = Guid.NewGuid().ToString("N");

            var savedFavoritesEntry = GetSavedFavorites(userId, developmentId, string.Empty, string.Empty);

            _savedFavoritesRepository.Any(x => x.UserId == userId && x.DynamicsDevelopmentId == developmentId).ReturnsForAnyArgs(false);
            _savedFavoritesRepository.WhenForAnyArgs(x => x.Insert(savedFavoritesEntry)).Do(call => throw new Exception());

            _savedFavoritesService.Save(savedFavoritesEntry);

            _savedFavoritesRepository.DidNotReceive().Insert(savedFavoritesEntry, Arg.Any<bool>());
            Assert.False(_savedFavoritesService.IsSuccess);
        }

        [Fact]
        public void Remove_IncorrectItemId_DoesNotCallRepositoryGetAndDeleteMethods()
        {
            //Arrange
            var userId = Guid.NewGuid();

            //Act
            _savedFavoritesService.Remove(userId, string.Empty, "development");

            //Assert
            _savedFavoritesRepository.DidNotReceive().Delete(Arg.Any<SavedFavorites>(), Arg.Any<bool>());
            _savedFavoritesRepository.DidNotReceive().Get(Arg.Any<Expression<Func<SavedFavorites, bool>>>(),
                Arg.Any<Func<IQueryable<SavedFavorites>, IOrderedQueryable<SavedFavorites>>>());
        }

        [Fact]
        public void Remove_NotExistingItemId_DoesNotCallRepositoryDeleteMethod()
        {
            //Arrange
            var userId = Guid.NewGuid();
            var developmentId = Guid.NewGuid().ToString("N");
            _savedFavoritesRepository.Get(Arg.Any<Expression<Func<SavedFavorites, bool>>>(),
                Arg.Any<Func<IQueryable<SavedFavorites>, IOrderedQueryable<SavedFavorites>>>()).Returns(new List<SavedFavorites>());
            var savedFavoritesService = new SavedFavoritesService(_savedFavoritesRepository);

            //Act
            savedFavoritesService.Remove(userId, developmentId, "development");

            //Assert
            _savedFavoritesRepository.DidNotReceive().Delete(Arg.Any<SavedFavorites>(), Arg.Any<bool>());
        }

        [Fact]
        public void Remove_ExistingItemId_CallsRepositoryDeleteMethod()
        {
            //Arrange
            var userId = Guid.NewGuid();
            var developmentId = Guid.NewGuid().ToString("N");
            _savedFavoritesRepository.Get(Arg.Any<Expression<Func<SavedFavorites, bool>>>(),
                Arg.Any<Func<IQueryable<SavedFavorites>, IOrderedQueryable<SavedFavorites>>>()).Returns(new List<SavedFavorites>
            {
                new SavedFavorites
                {
                    Id = Guid.NewGuid(),
                    DynamicsDevelopmentId = developmentId,
                    SavedDate = DateTime.Now
                }
            });
            var savedFavoritesService = new SavedFavoritesService(_savedFavoritesRepository);

            //Act
            savedFavoritesService.Remove(userId, developmentId, "development");

            //Assert
            _savedFavoritesRepository.Received().Delete(Arg.Any<SavedFavorites>(), Arg.Any<bool>());
        }

        [Fact]
        public void Remove_ThrowsException_NotSuccessful()
        {
            _savedFavoritesRepository.Get().ThrowsForAnyArgs(new Exception());

            var savedFavoritesService = new SavedFavoritesService(_savedFavoritesRepository);
            savedFavoritesService.Remove(Guid.NewGuid(), Guid.NewGuid().ToString(), string.Empty);

            Assert.False(savedFavoritesService.IsSuccess);
        }

        [Fact]
        public void RemoveAllByUserId_Default_CallsRepositoryDeleteMethod()
        {
            var userId = Guid.NewGuid();

            _savedFavoritesRepository.Get(x => x.UserId == userId).ReturnsForAnyArgs(new List<SavedFavorites>
            {
                new SavedFavorites
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    DynamicsPhaseId = Guid.NewGuid().ToString(),
                    SavedDate = DateTime.Now
                }
            });

            var savedFavoritesService = new SavedFavoritesService(_savedFavoritesRepository);
            savedFavoritesService.RemoveAllByUserId(userId);

            Assert.True(savedFavoritesService.IsSuccess);
        }

        [Fact]
        public void RemoveAllByUserId_ThrowsException_NotSuccessful()
        {
            var userId = Guid.NewGuid();

            _savedFavoritesRepository.Get(x => x.UserId == userId).ThrowsForAnyArgs(new Exception());

            var savedFavoritesService = new SavedFavoritesService(_savedFavoritesRepository);
            savedFavoritesService.RemoveAllByUserId(userId);

            Assert.False(savedFavoritesService.IsSuccess);
        }

        [Fact]
        public void RemoveAllByList_Default_IsSuccessful()
        {
            var savedEntries = new List<SavedFavorites>
            {
                new SavedFavorites
                {
                    Id = Guid.NewGuid(),
                    UserId = Guid.NewGuid(),
                    DynamicsDevelopmentId = Guid.NewGuid().ToString()
                }
            };

            var savedFavoritesService = new SavedFavoritesService(_savedFavoritesRepository);
            savedFavoritesService.RemoveAllByList(savedEntries);

            Assert.True(savedFavoritesService.IsSuccess);
        }

        [Fact]
        public void RemoveAllByList_Default_NotSuccessful()
        {
            var savedEntries = new List<SavedFavorites>
            {
                new SavedFavorites
                {
                    Id = Guid.NewGuid(),
                    UserId = Guid.NewGuid(),
                    DynamicsDevelopmentId = Guid.NewGuid().ToString()
                }
            };

            _savedFavoritesRepository.WhenForAnyArgs(x => x.Delete(savedEntries)).Do(call => throw new Exception());

            var savedFavoritesService = new SavedFavoritesService(_savedFavoritesRepository);
            savedFavoritesService.RemoveAllByList(savedEntries);

            Assert.False(savedFavoritesService.IsSuccess);
        }

        [Fact]
        public void IsDataAlreadySaved_Default_ReturnsBool()
        {
            var userId = Guid.NewGuid();
            var developmentId = Guid.NewGuid().ToString("N");
            var phaseId = Guid.NewGuid().ToString("N");
            var propertyId = Guid.NewGuid().ToString("N");

            var savedFavoritesEntry = GetSavedFavorites(userId, developmentId, phaseId, propertyId);

            var result = _savedFavoritesService.IsDataAlreadySaved(userId, developmentId, phaseId, propertyId);

            Assert.Equal(developmentId, savedFavoritesEntry.DynamicsDevelopmentId);
            Assert.True(_savedFavoritesService.IsSuccess);
            Assert.False(result);
        }

        [Fact]
        public void IsDataAlreadySaved_ThrowsException_ReturnsBool()
        {
            var userId = Guid.NewGuid();
            var developmentId = Guid.NewGuid().ToString("N");
            var phaseId = Guid.NewGuid().ToString("N");
            var propertyId = Guid.NewGuid().ToString("N");
            
            _savedFavoritesRepository.Any(x => x.UserId == userId
                                               && x.DynamicsDevelopmentId == developmentId).ThrowsForAnyArgs(new Exception());

            var savedFavoritesService = new SavedFavoritesService(_savedFavoritesRepository);
            var result = savedFavoritesService.IsDataAlreadySaved(userId, developmentId, phaseId, propertyId);

            Assert.False(savedFavoritesService.IsSuccess);
            Assert.False(result);
        }

        [Fact]
        public void GetSavedDevelopmentsByUser_WhenUserHasSavedDevelopment_ReturnsData()
        {
            //Arrange
            var userId = Guid.NewGuid();
            _savedFavoritesRepository.Get(Arg.Any<Expression<Func<SavedFavorites, bool>>>(),
                Arg.Any<Func<IQueryable<SavedFavorites>, IOrderedQueryable<SavedFavorites>>>()).Returns(new List<SavedFavorites>
            {
                new SavedFavorites
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    DynamicsDevelopmentId = Guid.NewGuid().ToString("N"),
                    SavedDate = DateTime.Now
                }
            });
            var savedFavoritesService = new SavedFavoritesService(_savedFavoritesRepository);

            //Act
            var result = savedFavoritesService.GetSavedDevelopmentsByUser(userId, "development");

            //Arrange
            Assert.Single(result);
        }

        [Fact]
        public void GetSavedDevelopmentsByUser_WhenUserHasSavedPhase_ReturnsData()
        {
            //Arrange
            var userId = Guid.NewGuid();
            _savedFavoritesRepository.Get(Arg.Any<Expression<Func<SavedFavorites, bool>>>(),
                Arg.Any<Func<IQueryable<SavedFavorites>, IOrderedQueryable<SavedFavorites>>>()).Returns(new List<SavedFavorites>
            {
                new SavedFavorites
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    DynamicsPhaseId = Guid.NewGuid().ToString("N"),
                    SavedDate = DateTime.Now
                }
            });
            var savedFavoritesService = new SavedFavoritesService(_savedFavoritesRepository);

            //Act
            var result = savedFavoritesService.GetSavedDevelopmentsByUser(userId, "phase");

            //Arrange
            Assert.Single(result);
        }

        [Fact]
        public void GetSavedDevelopmentsByUser_WhenUserHasSavedProperty_ReturnsData()
        {
            //Arrange
            var userId = Guid.NewGuid();
            _savedFavoritesRepository.Get(Arg.Any<Expression<Func<SavedFavorites, bool>>>(),
                Arg.Any<Func<IQueryable<SavedFavorites>, IOrderedQueryable<SavedFavorites>>>()).ReturnsForAnyArgs(new List<SavedFavorites>
            {
                new SavedFavorites
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    DynamicsPropertyId = Guid.NewGuid().ToString("N"),
                    SavedDate = DateTime.Now
                }
            });
            var savedFavoritesService = new SavedFavoritesService(_savedFavoritesRepository);

            //Act
            var result = savedFavoritesService.GetSavedDevelopmentsByUser(userId, "property");

            //Arrange
            Assert.Single(result);
        }

        [Fact]
        public void GetSavedDevelopmentsByUser_WhenUserIsGuidEmpty_ReturnsEmptyList()
        {
            //Arrange
            _savedFavoritesRepository.Get(Arg.Any<Expression<Func<SavedFavorites, bool>>>(),
                Arg.Any<Func<IQueryable<SavedFavorites>, IOrderedQueryable<SavedFavorites>>>()).Returns(new List<SavedFavorites>
            {
                new SavedFavorites
                {
                    Id = Guid.NewGuid(),
                    DynamicsDevelopmentId = Guid.NewGuid().ToString("N"),
                    SavedDate = DateTime.Now
                }
            });
            var savedFavoritesService = new SavedFavoritesService(_savedFavoritesRepository);

            //Act
            var result = savedFavoritesService.GetSavedDevelopmentsByUser(Guid.Empty, "development");

            //Arrange
            Assert.Empty(result);
        }

        [Fact]
        public void GetSavedFavorites_Default_ReturnsItems()
        {
            var types = new List<string> {"development", "phase", "property"};
            var development = GetSavedFavorites(Guid.NewGuid(), Guid.NewGuid().ToString(), string.Empty, string.Empty);
            var phase = GetSavedFavorites(Guid.NewGuid(), string.Empty, Guid.NewGuid().ToString(), string.Empty);
            var property = GetSavedFavorites(Guid.NewGuid(), string.Empty, string.Empty, Guid.NewGuid().ToString());

            _savedFavoritesRepository.Get(Arg.Any<Expression<Func<SavedFavorites, bool>>>(),
                Arg.Any<Func<IQueryable<SavedFavorites>, IOrderedQueryable<SavedFavorites>>>()).Returns(new List<SavedFavorites>
            {
                development,
                phase,
                property
            });

            var savedFavoritesService = new SavedFavoritesService(_savedFavoritesRepository);

            var result = savedFavoritesService.GetSavedFavorites(types);

            Assert.NotEmpty(result);
            Assert.Contains(development, result);
            Assert.Contains(phase, result);
            Assert.Contains(property, result);
        }

        [Fact]
        public void GetSavedFavorites_RepositoryThrowsException_ReturnsEmptyList()
        {
            var types = new List<string> { "development", "phase", "property" };

            _savedFavoritesRepository.Get(Arg.Any<Expression<Func<SavedFavorites, bool>>>(),
                    Arg.Any<Func<IQueryable<SavedFavorites>, IOrderedQueryable<SavedFavorites>>>())
                .ThrowsForAnyArgs(new Exception());

            var savedFavoritesService = new SavedFavoritesService(_savedFavoritesRepository);

            var result = savedFavoritesService.GetSavedFavorites(types);

            Assert.Empty(result);
        }

        private static SavedFavorites GetSavedFavorites(Guid userId, string developmentId, string phaseId, string propertyId)
        {
            return new SavedFavorites
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                DynamicsDevelopmentId = developmentId,
                DynamicsPhaseId = phaseId,
                DynamicsPropertyId = propertyId,
                SavedDate = DateTime.Now
            };
        }
    }
}
