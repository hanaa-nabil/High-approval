namespace HireQuestVR.Application.DTOs.Auth
{
    public record AuthResponse(
    string Token,
    string RefreshToken,
    DateTime Expiration,
    string Email,
    string UserId
);
}
