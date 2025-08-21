namespace u_navigator_backend.Application.DTOs.Reaction;

public class CreateReactionDto
{
    public string UserId { get; set; } = string.Empty;
    public string? PostId { get; set; }
    public string? CommentId { get; set; }
    public string? ConsultantCommentId { get; set; }
    public string ReactionType { get; set; } = "Like"; // enum as string from client
}