using AutoMapper;
using HireQuestVR.Application.DTOs.Auth;
using HireQuestVR.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace HireQuestVR.Application.Mappings
{
    public class AuthMappingProfile : Profile
    {
        public AuthMappingProfile()
        {
            CreateMap<RegisterRequest, User>()
               .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email))
               .ForMember(dest => dest.NormalizedEmail, opt => opt.MapFrom(src => src.Email.ToUpper()))
               .ForMember(dest => dest.NormalizedUserName, opt => opt.MapFrom(src => src.Email.ToUpper()))
               .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true))
               .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
               .ForMember(dest => dest.EmailConfirmed, opt => opt.MapFrom(src => false))
               .ForMember(dest => dest.OtpAttempts, opt => opt.MapFrom(src => 0))
               // Ignore all properties that shouldn't be mapped from RegisterRequest
               .ForMember(dest => dest.Id, opt => opt.Ignore())
               .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
               .ForMember(dest => dest.SecurityStamp, opt => opt.Ignore())
               .ForMember(dest => dest.ConcurrencyStamp, opt => opt.Ignore())
               .ForMember(dest => dest.PhoneNumberConfirmed, opt => opt.Ignore())
               .ForMember(dest => dest.TwoFactorEnabled, opt => opt.Ignore())
               .ForMember(dest => dest.LockoutEnd, opt => opt.Ignore())
               .ForMember(dest => dest.LockoutEnabled, opt => opt.Ignore())
               .ForMember(dest => dest.AccessFailedCount, opt => opt.Ignore())
               .ForMember(dest => dest.LastLoginAt, opt => opt.Ignore())
               .ForMember(dest => dest.RefreshToken, opt => opt.Ignore())
               .ForMember(dest => dest.RefreshTokenExpiryTime, opt => opt.Ignore())
               .ForMember(dest => dest.Interviews, opt => opt.Ignore())
               .ForMember(dest => dest.OtpCode, opt => opt.Ignore())
               .ForMember(dest => dest.OtpExpiryTime, opt => opt.Ignore())
               .ForMember(dest => dest.PasswordResetToken, opt => opt.Ignore())
               .ForMember(dest => dest.PasswordResetTokenExpiryTime, opt => opt.Ignore())
               .ForMember(dest => dest.ProfilePictureURL, opt => opt.MapFrom(src =>
                   string.IsNullOrWhiteSpace(src.ProfilePictureURL)
                   ? $"https://ui-avatars.com/api/?name={src.FirstName}+{src.LastName}&background=random&size=200&bold=true"
                   : src.ProfilePictureURL));

            // User -> AuthResponse (for token generation)
            // Note: Token and RefreshToken will be set after mapping
            CreateMap<User, AuthResponse>()
                .ForMember(dest => dest.Token, opt => opt.Ignore())
                .ForMember(dest => dest.RefreshToken, opt => opt.Ignore())
                .ForMember(dest => dest.Expiration, opt => opt.Ignore())
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.Id));

        }
    
    }
}