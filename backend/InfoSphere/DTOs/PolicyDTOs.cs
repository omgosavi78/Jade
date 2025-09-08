using System.ComponentModel.DataAnnotations;

namespace InfoSphere.DTOs
{
    public class PolicyDto
    {
        public long PolicyId { get; set; }
        public string Title { get; set; } = string.Empty;
        public long CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public string? Summary { get; set; }
        public string PolicyUrl { get; set; } = string.Empty;
        public string? Version { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public bool IsPublished { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class CreatePolicyRequest
    {
        [Required]
        [MaxLength(255)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public long CategoryId { get; set; }

        public string? Summary { get; set; }

        [Required]
        [MaxLength(1000)]
        public string PolicyUrl { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Version { get; set; }

        public DateTime? EffectiveDate { get; set; }

        public bool IsPublished { get; set; } = false;
    }

    public class UpdatePolicyRequest
    {
        [Required]
        [MaxLength(255)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public long CategoryId { get; set; }

        public string? Summary { get; set; }

        [Required]
        [MaxLength(1000)]
        public string PolicyUrl { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Version { get; set; }

        public DateTime? EffectiveDate { get; set; }

        public bool IsPublished { get; set; }
    }

    public class PolicySearchRequest
    {
        public long? CategoryId { get; set; }
        public string? Query { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}

