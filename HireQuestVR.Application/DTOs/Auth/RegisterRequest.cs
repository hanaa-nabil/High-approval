using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
namespace HireQuestVR.Application.DTOs.Auth
{
    public record RegisterRequest
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [MaxLength(100, ErrorMessage = "Email must not exceed 100 characters")]
        [DefaultValue("john.doe@example.com")]
        public string Email { get; init; }

        [Required(ErrorMessage = "Password is required")]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters long")]
        [MaxLength(128, ErrorMessage = "Password must not exceed 128 characters")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,}$",
            ErrorMessage = "Password must contain at least one uppercase letter, one lowercase letter, one number, and one special character")]
        [DefaultValue("Password123!")]
        public string Password { get; init; }

        [Required(ErrorMessage = "First name is required")]
        [MinLength(2, ErrorMessage = "First name must be at least 2 characters long")]
        [MaxLength(50, ErrorMessage = "First name must not exceed 50 characters")]
        [RegularExpression(@"^[a-zA-Z\s\-']+$", ErrorMessage = "First name can only contain letters, spaces, hyphens, and apostrophes")]
        [DefaultValue("John")]
        public string FirstName { get; init; }

        [Required(ErrorMessage = "Last name is required")]
        [MinLength(2, ErrorMessage = "Last name must be at least 2 characters long")]
        [MaxLength(50, ErrorMessage = "Last name must not exceed 50 characters")]
        [RegularExpression(@"^[a-zA-Z\s\-']+$", ErrorMessage = "Last name can only contain letters, spaces, hyphens, and apostrophes")]
        [DefaultValue("Doe")]
        public string LastName { get; init; }

        [Phone(ErrorMessage = "Invalid phone number format")]
        [RegularExpression(@"^\+\d{10,15}$", ErrorMessage = "Phone number must be in international format (e.g., +201234567890)")]
        public string? PhoneNumber { get; init; }

        [MaxLength(100, ErrorMessage = "Country must not exceed 100 characters")]
        public string? Country { get; init; }
         
        public string? ProfilePictureURL { get; init; }

    }
}
