using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InfoSphere.Models
{
    [Table("contributions")]
    public class Contribution
    {
        [Key]
        [Column("contribution_id")]
        public long ContributionId { get; set; }

        [Required]
        [Column("employee_id")]
        public long EmployeeId { get; set; }

        [Required]
        [MaxLength(255)]
        [Column("title")]
        public string Title { get; set; } = string.Empty;

        [Required]
        [Column("description")]
        public string Description { get; set; } = string.Empty;

        [Column("suggested_category_id")]
        public long? SuggestedCategoryId { get; set; }

        [MaxLength(1000)]
        [Column("suggested_policy_url")]
        public string? SuggestedPolicyUrl { get; set; }

        [Required]
        [Column("status")]
        public string Status { get; set; } = "pending";

        [Column("reviewed_by_admin")]
        public long? ReviewedByAdmin { get; set; }

        [MaxLength(1000)]
        [Column("review_note")]
        public string? ReviewNote { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        [Column("reviewed_at")]
        public DateTime? ReviewedAt { get; set; }

        // Navigation properties
        [ForeignKey("EmployeeId")]
        public virtual Employee Employee { get; set; } = null!;

        [ForeignKey("SuggestedCategoryId")]
        public virtual Category? SuggestedCategory { get; set; }

        [ForeignKey("ReviewedByAdmin")]
        public virtual Admin? ReviewedByAdminNavigation { get; set; }
    }
}

