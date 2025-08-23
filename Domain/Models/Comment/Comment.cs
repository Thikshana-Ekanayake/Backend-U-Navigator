using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace u_navigator_backend.Domain.Models.Comment;

public class Comment
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    [BsonElement("id")]
    public string Id { get; set; } = string.Empty;

    // FK: users._id
    [BsonElement("user_id")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string UserId { get; set; } = string.Empty;

    // FK: community_posts._id
    [BsonElement("post_id")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string PostId { get; set; } = string.Empty;

    // ER field name is `comment`
    [BsonElement("comment")]
    public string CommentText { get; set; } = string.Empty;

    [BsonElement("active_status")]
    public string ActiveStatus { get; set; } = "active";

    [BsonElement("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [BsonElement("updated_at")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}