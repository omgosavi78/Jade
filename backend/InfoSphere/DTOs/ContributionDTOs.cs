using System.ComponentModel.DataAnnotations;

namespace InfoSphere.DTOs
{
    public class ContributionDto
    {
        public long ContributionId { get; set; }
        public long EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public long? SuggestedCategoryId { get; set; }
        public string? SuggestedCategoryName { get; set; }
        public string? SuggestedPolicyUrl { get; set; }
        public string Status { get; set; } = string.Empty;
        public long? ReviewedByAdmin { get; set; }
        public string? ReviewNote { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime? ReviewedAt { get; set; }
    }

    public class CreateContributionRequest
    {
        [Required]
        [MaxLength(255)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        public long? SuggestedCategoryId { get; set; }

        [MaxLength(1000)]
        public string? SuggestedPolicyUrl { get; set; }
    }

    public class ReviewContributionRequest
    {
        [Required]
        public string Status { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? ReviewNote { get; set; }
    }
}

