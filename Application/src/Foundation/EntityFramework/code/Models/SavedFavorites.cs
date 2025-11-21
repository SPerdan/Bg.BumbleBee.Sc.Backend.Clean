using System;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.EntityFramework.Models
{
    [ExcludeFromCodeCoverage]
    public class SavedFavorites
    {
        [Key]
        [Required]
        public Guid Id { get; set; }

        [Required]
        public Guid UserId { get; set; }

        public string DynamicsDevelopmentId { get; set; }

        public string DynamicsPhaseId { get; set; }

        public string DynamicsPropertyId { get; set; }

        [Required]
        public DateTime SavedDate { get; set; }
    }
}