using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace u_navigator_backend.Domain.Models.Reaction;

public enum ReactionType
{
    Like,Dislike
}
public class Reaction
{
    [BsonId, BsonRepresentation(BsonType.ObjectId)]
    [BsonElement("id")]
    public string Id { get; set; } = string.Empty;

    [BsonElement("user_id"), BsonRepresentation(BsonType.ObjectId)]
    public string UserId { get; set; } = string.Empty;

    [BsonElement("post_id"), BsonRepresentation(BsonType.ObjectId)]
    public string? PostId { get; set; }

    [BsonElement("comment_id"), BsonRepresentation(BsonType.ObjectId)]
    public string? CommentId { get; set; }

    [BsonElement("consultant_comment_id"), BsonRepresentation(BsonType.ObjectId)]
    public string? ConsultantCommentId { get; set; }

    [BsonElement("reaction_type"), BsonRepresentation(BsonType.String)]
    public ReactionType ReactionType { get; set; } = ReactionType.Like;

    [BsonElement("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [BsonElement("updated_at")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}