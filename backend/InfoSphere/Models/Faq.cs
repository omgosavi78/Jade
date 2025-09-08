using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InfoSphere.Models
{
    [Table("faqs")]
    public class Faq
    {
        [Key]
        [Column("faq_id")]
        public long FaqId { get; set; }

        [Required]
        [MaxLength(500)]
        [Column("question")]
        public string Question { get; set; } = string.Empty;

        [Required]
        [Column("answer_html")]
        public string AnswerHtml { get; set; } = string.Empty;

        [Column("category_id")]
        public long? CategoryId { get; set; }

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
        public virtual Category? Category { get; set; }

        [ForeignKey("CreatedByAdmin")]
        public virtual Admin? CreatedByAdminNavigation { get; set; }

        [ForeignKey("UpdatedByAdmin")]
        public virtual Admin? UpdatedByAdminNavigation { get; set; }
    }
}

