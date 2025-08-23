namespace u_navigator_backend.Application.DTOs.Posts
{
    public class CommunityPostDto
    {
        public string Id { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string DegreeId { get; set; } = string.Empty;
        public string Caption { get; set; } = string.Empty;
        public string PostType { get; set; } = "text";

        public string? ImageKey { get; set; }
        public string? ImageUrl { get; set; }
        public string? ImageContentType { get; set; }
        public long? ImageSize { get; set; }

        public string ActiveStatus { get; set; } = "Active";
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
