using System.Collections.Generic;
using System.Threading.Tasks;
using ReviewMind2.Models;

namespace ReviewMind2.Services;

public interface IReviewService
{
    Task<IEnumerable<Review>> GetAllAsync();
    Task<Review?> GetByIdAsync(int id);
    Task<Review> AddAsync(Review review);
    Task<bool> DeleteAsync(int id);

    // 🔥 Очистка таблицы с сбросом AUTOINCREMENT
    Task ClearAllAndResetIdAsync();
}