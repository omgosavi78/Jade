using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InfoSphere.Models
{
    [Table("admins")]
    public class Admin
    {
        [Key]
        [Column("admin_id")]
        public long AdminId { get; set; }

        [Required]
        [MaxLength(255)]
        [Column("email")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        [Column("password_hash")]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        [Column("full_name")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [Column("role")]
        public string Role { get; set; } = "super_admin,content_admin,reviewer";

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("last_login_at")]
        public DateTime? LastLoginAt { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual ICollection<Policy> CreatedPolicies { get; set; } = new List<Policy>();
        public virtual ICollection<Policy> UpdatedPolicies { get; set; } = new List<Policy>();
        public virtual ICollection<Faq> CreatedFaqs { get; set; } = new List<Faq>();
        public virtual ICollection<Faq> UpdatedFaqs { get; set; } = new List<Faq>();
        public virtual ICollection<Contribution> ReviewedContributions { get; set; } = new List<Contribution>();
    }
}

