namespace u_navigator_backend.Application.DTOs.Interest;

public class InterestDto
{
    public string Id { get; set; } = string.Empty;
    public string DegreeId { get; set; } = string.Empty;
    public string StudentId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}