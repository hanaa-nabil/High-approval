using HireQuestVR.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace HireQuestVR.Domain.Models
{
    public class UserPreferences
    {
        [Key]
        public int UserPreferencesId { get; set; }
        [Required]
        public string UserId { get; set; } = string.Empty;
        [Required]
        public JobTitle JobTitle { get; set; } 
        [Required]
        public UserLevel UserLevel { get; set; } 
        [Required]
        public EnvironmentType EnvironmentType { get; set; } 
        [Required]
        public InterviewerPersonality InterviewerPersonality { get; set; }
        [Required]
        public InterviewerGender InterviewerGender { get; set; }
        [Required]
        public InterviewLanguage InterviewLanguage { get; set; }
        [Required]
        public DateTime LastUpdated { get; set; } 
        public virtual User? User { get; set; } = default!;
    }
}
