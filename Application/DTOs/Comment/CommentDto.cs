namespace u_navigator_backend.Application.DTOs.Comment;

public class CommentDto
{
    public string Id { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string PostId { get; set; } = string.Empty;
    public string CommentText { get; set; } = string.Empty;
    public string ActiveStatus { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}