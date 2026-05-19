using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ReviewMind2.Data;
using ReviewMind2.Models;

namespace ReviewMind2.Services;

public class ReviewService : IReviewService
{
    private readonly ReviewDbContext _dbContext;
    private readonly ISentimentService _sentimentService;
    private readonly ICategoryService _categoryService;
    private readonly ISmartRecommendationService _smartRecommendationService;

    public ReviewService(
        ReviewDbContext dbContext,
        ISentimentService sentimentService,
        ICategoryService categoryService,
        ISmartRecommendationService smartRecommendationService)
    {
        _dbContext = dbContext;
        _sentimentService = sentimentService;
        _categoryService = categoryService;
        _smartRecommendationService = smartRecommendationService;
    }

    public async Task<IEnumerable<Review>> GetAllAsync() =>
        await _dbContext.Reviews.OrderByDescending(r => r.CreatedAt).ToListAsync();

    public async Task<Review?> GetByIdAsync(int id) =>
        await _dbContext.Reviews.FindAsync(id);

    public async Task<Review> AddAsync(Review review)
    {
        // 1️⃣ Анализ тональности (ML + контекстная коррекция)
        review.Sentiment = _sentimentService.Analyze(review.Text);
        review.Confidence = _sentimentService.GetConfidence(review.Text, review.Sentiment);

        // 2️⃣ Классификация категории
        review.Category = _categoryService.Classify(review.Text);

        // 3️⃣ Генерация умной рекомендации (асинхронно, с анализом истории)
        review.Recommendation = await _smartRecommendationService.GenerateAsync(
            review.Text, review.Sentiment, review.Category);

        var entry = await _dbContext.Reviews.AddAsync(review);
        await _dbContext.SaveChangesAsync();
        return entry.Entity;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var review = await _dbContext.Reviews.FindAsync(id);
        if (review is null) return false;

        _dbContext.Reviews.Remove(review);
        await _dbContext.SaveChangesAsync();
        return true;
    }

    public async Task ClearAllAndResetIdAsync()
    {
        await _dbContext.Database.ExecuteSqlRawAsync("DELETE FROM Reviews;");
        try
        {
            await _dbContext.Database.ExecuteSqlRawAsync("DELETE FROM sqlite_sequence WHERE name='Reviews';");
        }
        catch { /* sqlite_sequence может отсутствовать, если таблица создана без AUTOINCREMENT */ }
    }
}