using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using HireQuestVR.Domain.Models;

namespace HireQuestVR.Domain.Entities
{
    public class Interview
    {
        [Key]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [Required]
        public string UserId { get; set; } = default!;

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        public int GraduationYear { get; set; }

        public int YearsOfExperience { get; set; }

        [Required]
        [MaxLength(100)]
        public string TrackName { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Difficulty { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string InterviewerPersonality { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string QuestionMode { get; set; } = string.Empty;

        public int NumQuestions { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? CompletedAt { get; set; }

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = "InProgress"; 

        public string? Summary { get; set; }

        [Column(TypeName = "decimal(3,1)")]
        public decimal AverageScore { get; set; }

        // Navigation Properties
        [ForeignKey(nameof(UserId))]
        public virtual User User { get; set; } = default!;

        public virtual ICollection<InterviewQuestion> Questions { get; set; } = new List<InterviewQuestion>();
    }
}