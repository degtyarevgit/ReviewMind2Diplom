namespace ReviewMind2.Services;

public interface ISentimentService
{
    string Analyze(string text);
    double GetConfidence(string text, string sentiment);
}