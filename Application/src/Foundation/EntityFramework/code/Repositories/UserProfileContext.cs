using BG.Foundation.EntityFramework.Models;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace BG.Foundation.EntityFramework.Repositories
{
    public class UserProfileContext : DbContext
    {
        public UserProfileContext() : base("UserProfileContext")
        {

        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();
            modelBuilder.Conventions.Remove<DecimalPropertyConvention>();
            modelBuilder.Conventions.Add(new DecimalPropertyConvention(25, 22));

            modelBuilder.Entity<SavedSearches>().Property(x => x.Latitude).HasPrecision(25, 22);
            modelBuilder.Entity<SavedSearches>().Property(x => x.Longitude).HasPrecision(25, 22);
        }

        public DbSet<SavedFavorites> SavedFavorites { get; set; }
        public DbSet<SavedSearches> SavedSearch { get; set; }
    }
}