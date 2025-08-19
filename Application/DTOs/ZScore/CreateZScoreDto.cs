using System.ComponentModel.DataAnnotations;

namespace u_navigator_backend.Application.DTOs.ZScore;

public class CreateZScoreDto
{
    [Required, MinLength(1)]
    public string DistrictMetaCode { get; set; } = string.Empty;

    [Required, MinLength(1)]
    public string DegreeUniCode { get; set; } = string.Empty;

    [Required]
    public double ScoreValue { get; set; }

    [Required, Range(1900, 3000)]
    public int Year { get; set; }
}