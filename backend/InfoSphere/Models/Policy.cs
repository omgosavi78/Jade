using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InfoSphere.Models
{
    [Table("policies")]
    public class Policy
    {
        [Key]
        [Column("policy_id")]
        public long PolicyId { get; set; }

        [Required]
        [MaxLength(255)]
        [Column("title")]
        public string Title { get; set; } = string.Empty;

        [Required]
        [Column("category_id")]
        public long CategoryId { get; set; }

        [Column("summary")]
        public string? Summary { get; set; }

        [Required]
        [MaxLength(1000)]
        [Column("policy_url")]
        public string PolicyUrl { get; set; } = string.Empty;

        [MaxLength(50)]
        [Column("version")]
        public string? Version { get; set; }

        [Column("effective_date")]
        public DateTime? EffectiveDate { get; set; }

        [Column("is_published")]
        public bool IsPublished { get; set; } = false;

        [Column("created_by_admin")]
        public long? CreatedByAdmin { get; set; }

        [Column("updated_by_admin")]
        public long? UpdatedByAdmin { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey("CategoryId")]
        public virtual Category Category { get; set; } = null!;

        [ForeignKey("CreatedByAdmin")]
        public virtual Admin? CreatedByAdminNavigation { get; set; }

        [ForeignKey("UpdatedByAdmin")]
        public virtual Admin? UpdatedByAdminNavigation { get; set; }
    }
}

