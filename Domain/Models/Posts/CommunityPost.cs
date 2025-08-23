using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace u_navigator_backend.Domain.Models.Posts
{
    public class CommunityPost
    {
        [BsonId, BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;

        [BsonElement("user_id"),   BsonRepresentation(BsonType.ObjectId)]
        public string UserId { get; set; } = string.Empty;

        [BsonElement("degree_id"),   BsonRepresentation(BsonType.ObjectId)]
        public string DegreeId { get; set; } = string.Empty;

        [BsonElement("caption")]
        public string Caption { get; set; } = string.Empty;

        // "image" | "text" | "question" (free-form string from frontend)
        [BsonElement("post_type")]
        public string PostType { get; set; } = "text";

        // Image metadata (optional)
        [BsonElement("image_key")]
        public string? ImageKey { get; set; }           // e.g., posts/{userId}/{ticks}_name.jpg

        [BsonElement("image_url")]
        public string? ImageUrl { get; set; }           // e.g., /uploads/posts/...

        [BsonElement("image_content_type")]
        public string? ImageContentType { get; set; }

        [BsonElement("image_size")]
        public long? ImageSize { get; set; }

        [BsonElement("active_status")]
        public string ActiveStatus { get; set; } = "Active";

        [BsonElement("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [BsonElement("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
