using System.ComponentModel.DataAnnotations;

namespace InfoSphere.DTOs
{
    public class FaqDto
    {
        public long FaqId { get; set; }
        public string Question { get; set; } = string.Empty;
        public string AnswerHtml { get; set; } = string.Empty;
        public long? CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public bool IsPublished { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class CreateFaqRequest
    {
        [Required]
        [MaxLength(500)]
        public string Question { get; set; } = string.Empty;

        [Required]
        public string AnswerHtml { get; set; } = string.Empty;

        public long? CategoryId { get; set; }

        public bool IsPublished { get; set; } = false;
    }

    public class UpdateFaqRequest
    {
        [Required]
        [MaxLength(500)]
        public string Question { get; set; } = string.Empty;

        [Required]
        public string AnswerHtml { get; set; } = string.Empty;

        public long? CategoryId { get; set; }

        public bool IsPublished { get; set; }
    }
}

