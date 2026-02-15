using AutoMapper;
using HireQuestVR.Application.DTOs.UserPreferences;
using HireQuestVR.Domain.Models;

namespace HireQuestVR.Application.Mappings
{
    public class UserPreferencesProfile : Profile 
    {
        public UserPreferencesProfile()
        {
            CreateMap<UserPreferencesDto, UserPreferences>().ReverseMap();
        }
    }
}
