namespace u_navigator_backend.Application.DTOs.ConsultantQualification;

public class CreateConsultantQualificationDto
{
    public string ConsultantId { get; set; } = string.Empty;
    public string UniversityId { get; set; } = string.Empty;
    public string Designation { get; set; } = string.Empty;
    public string ActiveStatus { get; set; } = string.Empty;
}