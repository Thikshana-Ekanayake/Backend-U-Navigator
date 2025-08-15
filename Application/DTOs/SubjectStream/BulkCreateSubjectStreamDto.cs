namespace u_navigator_backend.Application.DTOs.SubjectStream;

public class BulkCreateSubjectStreamDto
{
    public List<CreateSubjectStreamDto> Items { get; set; } = new();
}