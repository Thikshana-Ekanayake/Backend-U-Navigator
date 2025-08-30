namespace u_navigator_backend.Application.DTOs.Criteria;

public class CriteriaDto
{
    public string Id { get; set; } = default!;

    public string SubjectId { get; set; } = default!;
    public string SubjectMetaCode { get; set; } = default!;
    public string SubjectName { get; set; } = default!;      // <--- NEW
    public string SubjectType { get; set; } = default!;  

    public string DegreeId { get; set; } = default!;
    public string DegreeUniCode { get; set; } = default!;

    public string ResultId { get; set; } = default!;
    public string ResultMetaCode { get; set; } = default!;

    public bool IsMandatory { get; set; }


    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
}