namespace u_navigator_backend.Application.DTOs.Criteria;

public class UpdateCriteriaDto
{
    public string SubjectMetaCode { get; set; } = string.Empty;
    public string DegreeUniCode   { get; set; } = string.Empty; // CHANGED
    public string ResultMetaCode  { get; set; } = string.Empty;

    public bool IsMandatory { get; set; }
}