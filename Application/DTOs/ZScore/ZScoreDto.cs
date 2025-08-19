namespace u_navigator_backend.Application.DTOs.ZScore;

public class ZScoreDto
{
    public string Id { get; set; } = string.Empty;
    public string DegreeId { get; set; } = string.Empty;
    public string DistrictId { get; set; } = string.Empty;
    public double ScoreValue { get; set; }
    public int Year { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}