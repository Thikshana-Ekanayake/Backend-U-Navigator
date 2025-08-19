using System.ComponentModel.DataAnnotations;

namespace u_navigator_backend.Application.DTOs.ZScore;

public class UpdateZScoreDto
{
    [Required]
    public double ScoreValue { get; set; }

    [Required, Range(1900, 3000)]
    public int Year { get; set; }
}