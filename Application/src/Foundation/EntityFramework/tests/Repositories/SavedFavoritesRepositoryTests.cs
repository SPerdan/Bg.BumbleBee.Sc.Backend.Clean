using BG.Foundation.EntityFramework.Models;
using BG.Foundation.EntityFramework.Repositories;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Xunit;

namespace BG.Foundation.EntityFramework.Tests.Repositories
{
    public class SavedFavoritesRepositoryTests
    {
        private readonly DbSet<SavedFavorites> _mockDbSet;

        private readonly Guid _userId;
        private readonly string _developmentId;
        private readonly Guid _id;
        private readonly SavedFavorites _dataToAdd1;
        private readonly SavedFavorites _dataToAdd2;
        private readonly UserProfileContext _mockContext;

        public SavedFavoritesRepositoryTests()
        {
            _mockDbSet = Substitute.For<DbSet<SavedFavorites>, IQueryable<SavedFavorites>>();

            // Arrange
            _userId = Guid.NewGuid();
            _developmentId = Guid.NewGuid().ToString("N");

            var userId2 = Guid.NewGuid();

            _id = Guid.NewGuid();

            _dataToAdd1 = new SavedFavorites
            {
                DynamicsDevelopmentId = _developmentId,
                Id = _id,
                SavedDate = DateTime.Now,
                UserId = _userId,
                DynamicsPhaseId = Guid.NewGuid().ToString("N"),
                DynamicsPropertyId = Guid.NewGuid().ToString("N")
            };

            _dataToAdd2 = new SavedFavorites
            {
                DynamicsDevelopmentId = _developmentId,
                Id = Guid.NewGuid(),
                SavedDate = DateTime.Now.AddDays(-2),
                UserId = userId2,
                DynamicsPhaseId = Guid.NewGuid().ToString("N"),
                DynamicsPropertyId = Guid.NewGuid().ToString("N")
            };

            var data = new List<SavedFavorites>() { _dataToAdd1, _dataToAdd2 }.AsQueryable();
            ((IQueryable<SavedFavorites>)_mockDbSet).Provider.Returns(data.Provider);
            ((IQueryable<SavedFavorites>)_mockDbSet).Expression.Returns(data.Expression);
            ((IQueryable<SavedFavorites>)_mockDbSet).ElementType.Returns(data.ElementType);
            ((IQueryable<SavedFavorites>)_mockDbSet).GetEnumerator().Returns(data.GetEnumerator());

            _mockContext = Substitute.For<UserProfileContext>();
            _mockContext.Set<SavedFavorites>().Returns(_mockDbSet);
        }

        [Fact]
        public void AnySavedFavorites_Default_ReturnsNotNull()
        {
            // Act
            using (var savedFavoritesRepository = new SavedFavoritesRepository(_mockContext))
            {
                var result = savedFavoritesRepository.Any(x => x.UserId == _userId &&
                                                                x.DynamicsDevelopmentId == _developmentId);
                // Assert
                Assert.True(result);
            }
        }

        [Fact]
        public void GetSavedFavorites_Default_ReturnsNotNull()
        {
            // Act
            using (var savedFavoritesRepository = new SavedFavoritesRepository(_mockContext))
            {
                var result = savedFavoritesRepository.Get(x => x.DynamicsDevelopmentId == _developmentId)
                    .OrderByDescending(x => x.SavedDate).ToList();

                // Assert
                Assert.True(result.Count() == 2);
                Assert.True(result.FirstOrDefault()?.UserId == _userId);
            }
        }

        [Fact]
        public void GetByIdSavedFavorites_Default_ReturnsNull()
        {
            // Act
            using (var savedFavoritesRepository = new SavedFavoritesRepository(_mockContext))
            {
                var result = savedFavoritesRepository.GetById(_id);

                // Assert
                _mockDbSet.Received(1).Find(_id);
            }
        }

        [Fact]
        public void InsertSavedFavorites_Default_Saved()
        {
            // Act
            using (var savedFavoritesRepository = new SavedFavoritesRepository(_mockContext))
            {
                var data = new SavedFavorites
                {
                    DynamicsDevelopmentId = Guid.NewGuid().ToString(),
                    Id = Guid.NewGuid(),
                    SavedDate = DateTime.Now,
                    UserId = Guid.NewGuid(),
                    DynamicsPhaseId = Guid.NewGuid().ToString("N"),
                    DynamicsPropertyId = Guid.NewGuid().ToString("N")
                };
                savedFavoritesRepository.Insert(data, true);

                // Assert
                _mockContext.Received(1).SaveChanges();
            }
        }

        [Fact]
        public void DeleteSavedFavorites_Default_Saved()
        {
            using (var savedFavoritesRepository = new SavedFavoritesRepository(_mockContext))
            {
                _mockDbSet.Find(_id).Returns(_dataToAdd1);

                // Act
                savedFavoritesRepository.Delete(_id, true);

                // Assert
                _mockDbSet.Received(1).Remove(_dataToAdd1);
                _mockContext.Received(1).SaveChanges();
            }
        }

        [Fact]
        public void DeleteEntitiesSavedFavorites_Default_Saved()
        {
            // Act
            using (var savedFavoritesRepository = new SavedFavoritesRepository(_mockContext))
            {
                var entitiesToDelete = new List<SavedFavorites> { _dataToAdd2 };
                savedFavoritesRepository.Delete(entitiesToDelete, true);

                // Assert
                _mockDbSet.Received(1).RemoveRange(entitiesToDelete);
                _mockContext.Received(1).SaveChanges();
            }
        }

        [Fact]
        public void DisposeSavedFavorites_Default()
        {
            // Arrange
            var mockContext = Substitute.For<UserProfileContext>();
            mockContext.Set<SavedFavorites>().Returns(_mockDbSet);

            // Act
            using (var savedFavoritesRepository = new SavedFavoritesRepository(mockContext))
            {
                savedFavoritesRepository.Dispose();

                // Assert
                mockContext.Received(1).Dispose();
            }
        }
    }
}
