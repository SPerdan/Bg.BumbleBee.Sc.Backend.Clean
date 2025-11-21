using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.EntityFramework.Models
{
    [ExcludeFromCodeCoverage]
    public class SavedSearches
    {
        [Key]
        [Required]
        public Guid Id { get; set; }

        [Required]
        public Guid UserId { get; set; }

        [Required]
        public Guid ContactId { get; set; }

        [Column(TypeName = "nvarchar")]
        [StringLength(255)]
        public string SearchText { get; set; }

        [Column(TypeName = "decimal")]
        public decimal Longitude { get; set; }

        [Column(TypeName = "decimal")]
        public decimal Latitude { get; set; }

        [Column(TypeName = "nvarchar")]
        [StringLength(255)]
        public string BoundaryEntityType { get; set; }

        [Column(TypeName = "nvarchar")]
        [StringLength(100)]
        public string Price { get; set; }

        [Column(TypeName = "nvarchar")]
        [StringLength(100)]
        public string PropertyType { get; set; }

        [Column(TypeName = "int")]
        public int? Bedrooms { get; set; }

        [Column(TypeName = "bit")]
        public bool Alerts { get; set; }

        public DateTime? DateSentEmail { get; set; }

        [Required]
        public DateTime DateCreated { get; set; }
    }
}