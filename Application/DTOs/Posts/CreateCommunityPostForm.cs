namespace u_navigator_backend.Application.DTOs.Posts;

public class CreateCommunityPostForm
{
    public string UserId { get; set; } = string.Empty;
    public string DegreeId { get; set; } = string.Empty;
    public string Caption { get; set; } = string.Empty;

    // "image" | "text" | "question"  (frontend sends a string)
    public string PostType { get; set; } = "text";

    public string ActiveStatus { get; set; } = "Active";

    // Optional image for postType == "image"; ignored for others
    public IFormFile? Image { get; set; }
}