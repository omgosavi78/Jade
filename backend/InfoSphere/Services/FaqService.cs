using Microsoft.EntityFrameworkCore;
using InfoSphere.Data;
using InfoSphere.DTOs;
using InfoSphere.Models;

namespace InfoSphere.Services
{
    public class FaqService : IFaqService
    {
        private readonly InfoSphereContext _context;

        public FaqService(InfoSphereContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<FaqDto>> GetFaqsAsync()
        {
            return await _context.Faqs
                .Include(f => f.Category)
                .Where(f => f.IsPublished)
                .OrderByDescending(f => f.CreatedAt)
                .Select(f => new FaqDto
                {
                    FaqId = f.FaqId,
                    Question = f.Question,
                    AnswerHtml = f.AnswerHtml,
                    CategoryId = f.CategoryId,
                    CategoryName = f.Category != null ? f.Category.Name : null,
                    IsPublished = f.IsPublished,
                    CreatedAt = f.CreatedAt,
                    UpdatedAt = f.UpdatedAt
                })
                .ToListAsync();
        }

        public async Task<FaqDto?> GetFaqByIdAsync(long id)
        {
            var faq = await _context.Faqs
                .Include(f => f.Category)
                .FirstOrDefaultAsync(f => f.FaqId == id);

            if (faq == null) return null;

            return new FaqDto
            {
                FaqId = faq.FaqId,
                Question = faq.Question,
                AnswerHtml = faq.AnswerHtml,
                CategoryId = faq.CategoryId,
                CategoryName = faq.Category != null ? faq.Category.Name : null,
                IsPublished = faq.IsPublished,
                CreatedAt = faq.CreatedAt,
                UpdatedAt = faq.UpdatedAt
            };
        }

        public async Task<FaqDto> CreateFaqAsync(CreateFaqRequest request, long adminId)
        {
            // Check if admin exists before setting foreign key
            var adminExists = adminId > 0 && await _context.Admins.AnyAsync(a => a.AdminId == adminId);
            
            var faq = new Faq
            {
                Question = request.Question,
                AnswerHtml = request.AnswerHtml,
                CategoryId = request.CategoryId,
                IsPublished = request.IsPublished,
                CreatedByAdmin = adminExists ? adminId : null,
                UpdatedByAdmin = adminExists ? adminId : null
            };

            _context.Faqs.Add(faq);
            await _context.SaveChangesAsync();

            var createdFaq = await _context.Faqs
                .Include(f => f.Category)
                .FirstAsync(f => f.FaqId == faq.FaqId);

            return new FaqDto
            {
                FaqId = createdFaq.FaqId,
                Question = createdFaq.Question,
                AnswerHtml = createdFaq.AnswerHtml,
                CategoryId = createdFaq.CategoryId,
                CategoryName = createdFaq.Category != null ? createdFaq.Category.Name : null,
                IsPublished = createdFaq.IsPublished,
                CreatedAt = createdFaq.CreatedAt,
                UpdatedAt = createdFaq.UpdatedAt
            };
        }

        public async Task<FaqDto?> UpdateFaqAsync(long id, UpdateFaqRequest request, long adminId)
        {
            var faq = await _context.Faqs.FindAsync(id);
            if (faq == null) return null;

            faq.Question = request.Question;
            faq.AnswerHtml = request.AnswerHtml;
            faq.CategoryId = request.CategoryId;
            faq.IsPublished = request.IsPublished;
            faq.UpdatedByAdmin = adminId;
            faq.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var updatedFaq = await _context.Faqs
                .Include(f => f.Category)
                .FirstAsync(f => f.FaqId == faq.FaqId);

            return new FaqDto
            {
                FaqId = updatedFaq.FaqId,
                Question = updatedFaq.Question,
                AnswerHtml = updatedFaq.AnswerHtml,
                CategoryId = updatedFaq.CategoryId,
                CategoryName = updatedFaq.Category != null ? updatedFaq.Category.Name : null,
                IsPublished = updatedFaq.IsPublished,
                CreatedAt = updatedFaq.CreatedAt,
                UpdatedAt = updatedFaq.UpdatedAt
            };
        }

        public async Task<bool> DeleteFaqAsync(long id)
        {
            var faq = await _context.Faqs.FindAsync(id);
            if (faq == null) return false;

            _context.Faqs.Remove(faq);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}

