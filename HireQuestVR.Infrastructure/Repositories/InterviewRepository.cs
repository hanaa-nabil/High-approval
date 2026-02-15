using HireQuestVR.Application.Interfaces;
using HireQuestVR.Domain.Entities;
using HireQuestVR.Domain.Models;
using HireQuestVR.Infrastructure.DBContext;
using Microsoft.EntityFrameworkCore;

namespace HireQuestVR.Infrastructure.Repositories
{
    public class InterviewRepository : IInterviewRepository
    {
        private readonly ApplicationDbContext _context;

        public InterviewRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Interview> CreateInterviewAsync(Interview interview)
        {
            _context.Interviews.Add(interview);
            await _context.SaveChangesAsync();
            return interview;
        }

        public async Task<InterviewQuestion> AddQuestionAsync(InterviewQuestion question)
        {
            _context.InterviewQuestions.Add(question);
            await _context.SaveChangesAsync();
            return question;
        }

        public async Task<InterviewQuestion?> GetQuestionByIdAsync(int questionId)
        {
            return await _context.InterviewQuestions
                .FirstOrDefaultAsync(q => q.Id == questionId);
        }

        public async Task<InterviewQuestion> UpdateQuestionAsync(InterviewQuestion question)
        {
            _context.InterviewQuestions.Update(question);
            await _context.SaveChangesAsync();
            return question;
        }

        public async Task<Interview?> GetInterviewByIdWithQuestionsAsync(string interviewId)
        {
            return await _context.Interviews
                .Include(i => i.Questions)
                .FirstOrDefaultAsync(i => i.Id == interviewId);
        }

        public async Task<Interview> UpdateInterviewAsync(Interview interview)
        {
            _context.Interviews.Update(interview);
            await _context.SaveChangesAsync();
            return interview;
        }

        public async Task<List<Interview>> GetUserInterviewsAsync(string userId)
        {
            return await _context.Interviews
                .Include(i => i.Questions)
                .Where(i => i.UserId == userId)
                .ToListAsync();
        }
    }
}
