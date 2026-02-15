using HireQuestVR.Domain.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HireQuestVR.Domain.Models
{
    public class InterviewQuestion
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string InterviewId { get; set; } = default!;

        [Required]
        public string Question { get; set; } = string.Empty;

        public string? UserAnswer { get; set; }

        [Column(TypeName = "decimal(3,1)")]
        public decimal? Score { get; set; }

        public string? Feedback { get; set; }

        public string? AiFeedback { get; set; }

        public DateTime AskedAt { get; set; } = DateTime.UtcNow;

        public DateTime? AnsweredAt { get; set; }

        // Navigation Property
        [ForeignKey(nameof(InterviewId))]
        public virtual Interview Interview { get; set; } = default!;
    }
}
