namespace u_navigator_backend.Application.DTOs.SubjectStream;

public class SubjectStreamDto
{
    public string Id { get; set; } = default!;
    public string SubjectId { get; set; } = default!;
    public string StreamId  { get; set; } = default!;
    public string SubjectMetaCode { get; set; } 
    public string StreamMetaCode  { get; set; }
    public DateTime CreatedAtDatetime { get; set; }
    public DateTime UpdatedAtDatetime { get; set; }
}