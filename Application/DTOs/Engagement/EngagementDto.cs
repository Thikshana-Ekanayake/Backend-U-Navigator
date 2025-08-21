namespace u_navigator_backend.Application.DTOs.Engagement;

public class EngagementDto
{
    public string Id { get; set; } = string.Empty;
    public string DegreeId { get; set; } = string.Empty;
    public string UndergraduateId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}