using System.Threading.Tasks;

namespace ReviewMind2.Services;

public interface ISmartRecommendationService
{
    Task<string> GenerateAsync(string text, string sentiment, string category);
}