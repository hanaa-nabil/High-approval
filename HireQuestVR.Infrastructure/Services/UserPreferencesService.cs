using AutoMapper;
using HireQuestVR.Application.DTOs.UserPreferences;
using HireQuestVR.Application.Interfaces;
using HireQuestVR.Infrastructure.DBContext;
using Microsoft.EntityFrameworkCore;
using HireQuestVR.Domain.Models;

namespace HireQuestVR.Infrastructure.Services
{
    public class UserPreferencesService : IUserPreferencesService
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;
        public UserPreferencesService (ApplicationDbContext db,IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }
        public async Task<UserPreferencesDto> GetUserPreferencesAsync(string userId)
        {
            var entity = await _db.UserPreferences
                                  .FirstOrDefaultAsync(u => u.UserId == userId);
            return _mapper.Map<UserPreferencesDto>(entity);
        }
        public async Task<UserPreferencesDto> CreateUserPreferencesAsync(UserPreferencesDto dto)
        {
            var entity = _mapper.Map<UserPreferences>(dto);
            entity.LastUpdated = DateTime.UtcNow;
            await _db.UserPreferences.AddAsync(entity);
            await _db.SaveChangesAsync();
            return _mapper.Map<UserPreferencesDto>(entity);

        }
        public async Task<UserPreferencesDto> UpdateUserPreferencesAsync(UserPreferencesDto dto)
        {
            var entity = await _db.UserPreferences.FirstOrDefaultAsync(
                u=> u.UserId == dto.UserId
                );
            entity.JobTitle = dto.JobTitle;
            entity.UserLevel = dto.UserLevel;
            entity.EnvironmentType = dto.EnvironmentType;
            entity.InterviewerPersonality = dto.InterviewerPersonality;
            entity.InterviewerGender = dto.InterviewerGender;
            entity.InterviewLanguage = dto.InterviewLanguage;
            entity.LastUpdated = DateTime.UtcNow;
            _db.UserPreferences.Update(entity);
            await _db.SaveChangesAsync();
            return _mapper.Map<UserPreferencesDto>(entity);
        }
    }
}
