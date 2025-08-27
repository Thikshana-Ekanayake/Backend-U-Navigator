namespace u_navigator_backend.Application.DTOs.University;

public class UniversityOverviewDto

{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public string Website { get; set; } = string.Empty;
    public string LogoUrl { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string LocationUrl { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Ordered by InterestCount desc (then EngagementCount desc)
    public List<DegreeWithCountsDto> MostInterested { get; set; } = new();
}

public class DegreeWithCountsDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public long InterestCount { get; set; }
    public long EngagementCount { get; set; }
}
