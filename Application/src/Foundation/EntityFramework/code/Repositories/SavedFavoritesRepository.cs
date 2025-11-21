using BG.Foundation.EntityFramework.Models;

namespace BG.Foundation.EntityFramework.Repositories
{
    public class SavedFavoritesRepository : BaseRepository<SavedFavorites>, ISavedFavoritesRepository
    {
        public SavedFavoritesRepository(UserProfileContext dbContext) : base(dbContext)
        {

        }
    }
}