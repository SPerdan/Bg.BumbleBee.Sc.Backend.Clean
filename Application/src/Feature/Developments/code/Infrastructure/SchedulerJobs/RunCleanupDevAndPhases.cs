using BG.Feature.Developments.Models.DevelopmentsSearch;
using BG.Feature.Developments.Models.PhasesSearch;
using BG.Feature.Developments.Services;
using BG.Foundation.EntityFramework.Models;
using BG.Foundation.EntityFramework.Services;
using Sitecore.Configuration;
using Sitecore.Data.Items;
using Sitecore.Diagnostics;
using Sitecore.Sites;
using Sitecore.Tasks;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace BG.Feature.Developments.Infrastructure.SchedulerJobs
{
    public class RunCleanupDevAndPhases
    {
        private ISavedFavoritesService _savedFavoritesService;
        private IDevelopmentsSearchService _developmentsSearchService;
        private IPhasesSearchService _phasesSearchService;

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0060:Remove unused parameter",
            Justification = "This is the required structure for Scheduler Jobs, but in this case we don't need the parameters.")]
        public void Execute(Item[] items, CommandItem commandItem, ScheduleItem scheduleItem)
        {
            if (commandItem.Database.Name != Foundation.BumbleBeeScSettings.Constants.SitecoreTerms.Web)
            {
                return;
            }

            var website = Factory.GetSite(Foundation.BumbleBeeScSettings.Constants.SiteData.SiteName);
            website.Database = commandItem.Database;

            using (new SiteContextSwitcher(website))
            {
                _savedFavoritesService = DependencyResolver.Current.GetService<ISavedFavoritesService>();
                _developmentsSearchService = DependencyResolver.Current.GetService<IDevelopmentsSearchService>();
                _phasesSearchService = DependencyResolver.Current.GetService<IPhasesSearchService>();

                var types = new List<string>
                {
                    Foundation.BumbleBeeScSettings.Constants.SavedFavoritePropertiesTypes.Development,
                    Foundation.BumbleBeeScSettings.Constants.SavedFavoritePropertiesTypes.Phase
                };
                var dbSavedEntities = _savedFavoritesService.GetSavedFavorites(types).ToList();

                var entitiesToBeDeleted = new List<SavedFavorites>();
                entitiesToBeDeleted.AddRange(GetDevelopmentsToBeRemoved(dbSavedEntities.Where(x => !string.IsNullOrWhiteSpace(x.DynamicsDevelopmentId)).ToList()));
                entitiesToBeDeleted.AddRange(GetPhasesToBeRemoved(dbSavedEntities.Where(x => !string.IsNullOrWhiteSpace(x.DynamicsPhaseId)).ToList()));

                RemoveEntitiesFromDb(entitiesToBeDeleted);
            }
        }

        private IEnumerable<SavedFavorites> GetDevelopmentsToBeRemoved(IReadOnlyCollection<SavedFavorites> dbSavedDevelopments)
        {
            if (!dbSavedDevelopments.Any())
            {
                return new List<SavedFavorites>();
            }

            var dbDynamicsDevIds = dbSavedDevelopments.Select(x => x.DynamicsDevelopmentId).Distinct().ToList();
            var developmentQuery = new DevelopmentsQuery
            {
                DynamicsDevelopmentIds = dbDynamicsDevIds.Where(x => !string.IsNullOrWhiteSpace(x)),
                ExcludeCompleted = true
            };

            var indexDevelopments = _developmentsSearchService.SearchDevelopments(developmentQuery).Select(x => x.DynamicsDevelopmentId).ToList();

            var developmentsToBeDeleted = indexDevelopments.Any() ? dbDynamicsDevIds.Where(x => indexDevelopments.All(i => i != x)).ToList() : dbDynamicsDevIds;

            return !developmentsToBeDeleted.Any() ? new List<SavedFavorites>() : dbSavedDevelopments.Where(x => developmentsToBeDeleted.Contains(x.DynamicsDevelopmentId)).ToList();
        }

        private IEnumerable<SavedFavorites> GetPhasesToBeRemoved(IReadOnlyCollection<SavedFavorites> dbPhases)
        {
            if (!dbPhases.Any())
            {
                return new List<SavedFavorites>();
            }

            var dbDynamicsPhaseIds = dbPhases.ToList().ConvertAll(x => x.DynamicsPhaseId);
            var phasesQuery = new PhasesQuery
            {
                DynamicsPhaseIds = dbDynamicsPhaseIds.Where(x => !string.IsNullOrWhiteSpace(x)).Select(i => i).Distinct()
            };

            var indexedPhases = _phasesSearchService.SearchPhases(phasesQuery).Select(x => x.DynamicsPhaseId).ToList();

            var phasesIdsToBeDeleted = indexedPhases.Any() ? dbDynamicsPhaseIds.Where(x => indexedPhases.All(i => i != x)).ToList() : dbDynamicsPhaseIds;

            return !phasesIdsToBeDeleted.Any() ? new List<SavedFavorites>() : dbPhases.Where(x => phasesIdsToBeDeleted.Contains(x.DynamicsPhaseId)).ToList();
        }

        private void RemoveEntitiesFromDb(IReadOnlyCollection<SavedFavorites> entitiesToBeDeleted)
        {
            if (!entitiesToBeDeleted.Any())
            {
                Log.Info($"No entities to remove from database.", this);
                return;
            }

            _savedFavoritesService.RemoveAllByList(entitiesToBeDeleted);
            if (_savedFavoritesService.IsSuccess)
            {
                Log.Info($"Removed {entitiesToBeDeleted.Count} entities from database.", this);
            }
        }
    }
}