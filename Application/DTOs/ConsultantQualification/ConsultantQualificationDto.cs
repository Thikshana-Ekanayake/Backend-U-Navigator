namespace u_navigator_backend.Application.DTOs.ConsultantQualification;

public class ConsultantQualificationDto
{
    public string Id { get; set; } = string.Empty;
    public string ConsultantId { get; set; } = string.Empty;
    public string UniversityId { get; set; } = string.Empty;
    public string Designation { get; set; } = string.Empty;
    public string ActiveStatus { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}