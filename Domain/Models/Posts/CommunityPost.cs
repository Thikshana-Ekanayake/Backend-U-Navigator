// CommunityPost.cs
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace u_navigator_backend.Domain.Models.Posts
{
    public class CommunityPost
    {
        [BsonId, BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;

        [BsonElement("user_id"), BsonRepresentation(BsonType.ObjectId)]
        public string UserId { get; set; } = string.Empty;

        [BsonElement("degree_id"), BsonRepresentation(BsonType.ObjectId)]
        public string DegreeId { get; set; } = string.Empty;

        [BsonElement("caption")]
        public string Caption { get; set; } = string.Empty;

        [BsonElement("post_type")]
        public string PostType { get; set; } = "text";

        // ✅ New: store GridFS file id
        [BsonElement("image_file_id"), BsonRepresentation(BsonType.ObjectId)]
        public string? ImageFileId { get; set; }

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
