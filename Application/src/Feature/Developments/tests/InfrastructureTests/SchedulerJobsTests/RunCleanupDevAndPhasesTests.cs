using BG.Feature.Developments.Infrastructure.SchedulerJobs;
using BG.Feature.Developments.Models.DevelopmentsSearch;
using BG.Feature.Developments.Models.PhasesSearch;
using BG.Feature.Developments.Services;
using BG.Foundation.EntityFramework.Models;
using BG.Foundation.EntityFramework.Services;
using NSubstitute;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using Sitecore.Tasks;
using System;
using System.Collections.Generic;
using System.Web.Mvc;
using Xunit;

namespace BG.Feature.Developments.Tests.InfrastructureTests.SchedulerJobsTests
{
    public class RunCleanupDevAndPhasesTests : IDisposable
    {
        private Db _db;
        private readonly ISavedFavoritesService _savedFavoritesService;
        private readonly IDevelopmentsSearchService _developmentsSearchService;
        private readonly IPhasesSearchService _phasesSearchService;

        public RunCleanupDevAndPhasesTests()
        {
            _db = new Db("web");
            _savedFavoritesService = Substitute.For<ISavedFavoritesService>();
            _developmentsSearchService = Substitute.For<IDevelopmentsSearchService>();
            _phasesSearchService = Substitute.For<IPhasesSearchService>();

            var dependencyResolver = Substitute.For<IDependencyResolver>();
            dependencyResolver.GetService<ISavedFavoritesService>().Returns(_savedFavoritesService);
            dependencyResolver.GetService<IDevelopmentsSearchService>().Returns(_developmentsSearchService);
            dependencyResolver.GetService<IPhasesSearchService>().Returns(_phasesSearchService);
            DependencyResolver.SetResolver(dependencyResolver);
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
                SiteContextFactory.Reset();
            }
        }

        [Fact]
        public void RunCleanupDevAndPhases_NotWebDb_NotExecuting()
        {
            _db = new Db("master");
            var commandItemDb = new DbItem("CommandItem_", ID.NewID);
            var schedulerItemDb = new DbItem("SchedulerItem_", ID.NewID);

            _db.Add(commandItemDb);
            _db.Add(schedulerItemDb);

            var siteContext = SetFakeContext("master");
            using (new SiteContextSwitcher(siteContext))
            {
                var commandItem = Substitute.For<CommandItem>(_db.GetItem(commandItemDb.ID));
                commandItem.Database.Returns(_db.Database);
                var schedulerItem = Substitute.For<ScheduleItem>(_db.GetItem(schedulerItemDb.ID));

                var types = GetTypes();

                var runCleanupDevAndPhases = new RunCleanupDevAndPhases();
                runCleanupDevAndPhases.Execute(new List<Item>().ToArray(), commandItem, schedulerItem);

                _savedFavoritesService.DidNotReceive().GetSavedFavorites(types);
            }
        }

        [Fact]
        public void RunCleanupDevAndPhases_NoEntitiesToRemove_NoExecuting()
        {
            var commandItemDb = new DbItem("CommandItem_", ID.NewID);
            var schedulerItemDb = new DbItem("SchedulerItem_", ID.NewID);

            _db.Add(commandItemDb);
            _db.Add(schedulerItemDb);

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                SiteContextFactory.Sites.Add(siteContext.SiteInfo);
                var commandItem = Substitute.For<CommandItem>(_db.GetItem(commandItemDb.ID));
                commandItem.Database.Returns(_db.Database);
                var schedulerItem = Substitute.For<ScheduleItem>(_db.GetItem(schedulerItemDb.ID));
                var types = GetTypes();

                _savedFavoritesService.GetSavedFavorites(types).ReturnsForAnyArgs(new List<SavedFavorites>());

                var runCleanupDevAndPhases = new RunCleanupDevAndPhases();
                runCleanupDevAndPhases.Execute(new List<Item>().ToArray(), commandItem, schedulerItem);

                _developmentsSearchService.DidNotReceiveWithAnyArgs().SearchDevelopments(new DevelopmentsQuery());
                _phasesSearchService.DidNotReceiveWithAnyArgs().SearchPhases(new PhasesQuery());
                _savedFavoritesService.DidNotReceiveWithAnyArgs().RemoveAllByList(new List<SavedFavorites>());
            }
        }

        [Fact]
        public void RunCleanupDevAndPhases_WithEntitiesToRemove_Executing()
        {
            var dynamicsDevId = ID.NewID.ToShortID();
            var dynamicsPhaseId = ID.NewID.ToShortID();
            var commandItemDb = new DbItem("CommandItem_", ID.NewID);
            var schedulerItemDb = new DbItem("SchedulerItem_", ID.NewID);

            _db.Add(commandItemDb);
            _db.Add(schedulerItemDb);

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                SiteContextFactory.Sites.Add(siteContext.SiteInfo);
                var commandItem = Substitute.For<CommandItem>(_db.GetItem(commandItemDb.ID));
                commandItem.Database.Returns(_db.Database);
                var schedulerItem = Substitute.For<ScheduleItem>(_db.GetItem(schedulerItemDb.ID));
                var types = GetTypes();

                var savedFavorites = new List<SavedFavorites>
                {
                    new SavedFavorites
                    {
                        Id = Guid.NewGuid(),
                        UserId = Guid.NewGuid(),
                        DynamicsDevelopmentId = dynamicsDevId.ToString(),
                        DynamicsPhaseId = null,
                        DynamicsPropertyId = null
                    },
                    new SavedFavorites
                    {
                        Id = Guid.NewGuid(),
                        UserId = Guid.NewGuid(),
                        DynamicsDevelopmentId = null,
                        DynamicsPhaseId = dynamicsPhaseId.ToString(),
                        DynamicsPropertyId = null
                    }
                };

                var searchDevItem = new DevelopmentItem
                {
                    DynamicsDevelopmentId = ID.NewID.ToShortID().ToString()
                };

                var searchPhaseItem = new PhaseItem
                {
                    DynamicsPhaseId = ID.NewID.ToShortID().ToString()
                };

                _savedFavoritesService.GetSavedFavorites(types).ReturnsForAnyArgs(savedFavorites);
                _savedFavoritesService.IsSuccess.Returns(true);
                _developmentsSearchService.SearchDevelopments(new DevelopmentsQuery())
                    .ReturnsForAnyArgs(new List<DevelopmentItem>{searchDevItem});
                _phasesSearchService.SearchPhases(new PhasesQuery())
                    .ReturnsForAnyArgs(new List<PhaseItem>{searchPhaseItem});

                var runCleanupDevAndPhases = new RunCleanupDevAndPhases();
                runCleanupDevAndPhases.Execute(new List<Item>().ToArray(), commandItem, schedulerItem);

                _developmentsSearchService.ReceivedWithAnyArgs(1).SearchDevelopments(new DevelopmentsQuery());
                _phasesSearchService.ReceivedWithAnyArgs(1).SearchPhases(new PhasesQuery());
                _savedFavoritesService.ReceivedWithAnyArgs(1).RemoveAllByList(new List<SavedFavorites>());
            }
        }

        private static FakeSiteContext SetFakeContext(string database = "web")
        {
            // Arrange
            return new FakeSiteContext(new StringDictionary
            {
                ["rootPath"] = "/sitecore/content",
                ["database"] = database,
                ["name"] = "BKWebsite"
            });
        }

        private static List<string> GetTypes()
        {
            return new List<string>
            {
                Foundation.BumbleBeeScSettings.Constants.SavedFavoritePropertiesTypes.Development,
                Foundation.BumbleBeeScSettings.Constants.SavedFavoritePropertiesTypes.Phase
            };
        }
    }
}
