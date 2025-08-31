namespace u_navigator_backend.Application.DTOs.StudentSubjectResult;

public class StudentSubjectResultDto
{
    public string Id { get; set; } = string.Empty;
    public string StudentId { get; set; } = string.Empty;
    public string SubjectId { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
    public string SubjectType { get; set; } = string.Empty;

    public string ResultId { get; set; } = string.Empty;
    public string ResultName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}