namespace u_navigator_backend.Application.DTOs.Reaction;

public class ReactionDto
{
    public string Id { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string? PostId { get; set; }
    public string? CommentId { get; set; }
    public string? ConsultantCommentId { get; set; }
    public string ReactionType { get; set; } = "Like";
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}