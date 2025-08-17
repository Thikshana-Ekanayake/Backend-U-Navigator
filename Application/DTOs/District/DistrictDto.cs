namespace u_navigator_backend.Application.DTOs.District;

public class DistrictDto
{
    public string Id { get; set; } = default!;
    public string Name { get; set; } = string.Empty;
    public string MetaCode { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}