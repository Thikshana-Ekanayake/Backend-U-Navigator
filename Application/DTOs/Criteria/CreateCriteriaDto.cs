namespace u_navigator_backend.Application.DTOs.Criteria;

public class CreateCriteriaDto
{
    public string SubjectMetaCode { get; set; } = string.Empty;
    public string DegreeUniCode   { get; set; } = string.Empty; 
    public string ResultMetaCode  { get; set; } = string.Empty;

    public bool IsMandatory { get; set; }
}