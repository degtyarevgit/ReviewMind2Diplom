using System;
using System.ComponentModel.DataAnnotations;

namespace ReviewMind2.Models;

public class Review
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Text { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Поля для ИИ-анализа
    public string Sentiment { get; set; } = "Neutral";
    public double Confidence { get; set; } = 0.0;
    public string? Category { get; set; }
    public string? Recommendation { get; set; }
}