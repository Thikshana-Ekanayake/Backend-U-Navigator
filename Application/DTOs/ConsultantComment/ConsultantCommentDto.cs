namespace u_navigator_backend.Application.DTOs.ConsultantComment;

public class ConsultantCommentDto
{
    public string Id { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string DegreeId { get; set; } = string.Empty;
    public string ConsultantId { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;
    public string ActiveStatus { get; set; } = "active";
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    public int ReactionCount { get; set; } 
}