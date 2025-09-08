using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InfoSphere.Models
{
    [Table("employee_activity")]
    public class EmployeeActivity
    {
        [Key]
        [Column("activity_id")]
        public long ActivityId { get; set; }

        [Required]
        [Column("employee_id")]
        public long EmployeeId { get; set; }

        [Required]
        [Column("activity_type")]
        public string ActivityType { get; set; } = string.Empty;

        [Column("activity_meta")]
        public string? ActivityMeta { get; set; }

        [Column("occurred_at")]
        public DateTime OccurredAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey("EmployeeId")]
        public virtual Employee Employee { get; set; } = null!;
    }
}

