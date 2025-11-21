using BG.Foundation.EntityFramework.Models;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.EntityFramework.Repositories
{
    [ExcludeFromCodeCoverage]
    public class SavedSearchesRepository : BaseRepository<SavedSearches>, ISavedSearchesRepository
    {
        public SavedSearchesRepository(UserProfileContext dbContext) : base(dbContext)
        {

        }
    }
}