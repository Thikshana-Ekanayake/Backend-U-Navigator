namespace u_navigator_backend.Application.DTOs.Degree;

public class CreateDegreeDto
{
    public string FacultyId { get; set; }
    public string Name { get; set; }
    public string UniCode { get; set; }
    public string Description { get; set; }
    public string ImageUrl { get; set; }
    public string OlCriteriaDescription { get; set; }
    public int OlCriteriaMinCount { get; set; }
    public string AlCriteriaDescription { get; set; }
    public int AlCriteriaMinCount { get; set; }
    public string Duration { get; set; }
    public string DegreeType { get; set; }
    public List<string> Stream { get; set; } = new();
}