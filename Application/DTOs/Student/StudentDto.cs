namespace u_navigator_backend.Application.DTOs.Student;

public class StudentDto
{
    public string Id { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string StreamId { get; set; } = string.Empty;
    public string DistrictId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}