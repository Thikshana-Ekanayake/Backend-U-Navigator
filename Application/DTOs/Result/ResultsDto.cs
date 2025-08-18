namespace u_navigator_backend.Application.DTOs.Result;

public class ResultsDto
{
    public string Id { get; set; } = default!;
    public string MetaCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
}