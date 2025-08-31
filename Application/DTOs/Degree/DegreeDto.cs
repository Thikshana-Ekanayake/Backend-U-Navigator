namespace u_navigator_backend.Application.DTOs.Degree;

public class DegreeDto
{
    public string Id { get; set; }
    public string FacultyId { get; set; }
    public string UniversityId { get; set; }
    public string UniversityName { get; set; } 
    public string UniversityLogoUrl { get; set; }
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
    public long InterestCount { get; set; }
    public long EngagementCount { get; set; }
    public List<string> Stream { get; set; } = new();
}