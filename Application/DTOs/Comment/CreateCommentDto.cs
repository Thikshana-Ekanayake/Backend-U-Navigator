namespace u_navigator_backend.Application.DTOs.Comment;

public class CreateCommentDto
{
    public string UserId { get; set; } = string.Empty;
    public string PostId { get; set; } = string.Empty;
    public string CommentText { get; set; } = string.Empty;
    public string ActiveStatus { get; set; } = "active";
}