// CommunityPostDto.cs

using u_navigator_backend.Application.DTOs.Comment;

namespace u_navigator_backend.Application.DTOs.Posts
{
    public class CommunityPostDto
    {
        public string Id { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string DegreeId { get; set; } = string.Empty;
        public string Caption { get; set; } = string.Empty;
        public string PostType { get; set; } = "text";

        // ✅ Replace ImageKey/ImageUrl with GridFS id + a GET URL your API serves
        public string? ImageFileId { get; set; }
        public string? ImageUrl { get; set; } // e.g. /api/communityPost/image/{ImageFileId}
        public string? ImageContentType { get; set; }
        public long? ImageSize { get; set; }

        public string ActiveStatus { get; set; } = "Active";
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public List<CommentDto> Comments { get; set; } = new();
        public int ReactionCount { get; set; }
    }
}