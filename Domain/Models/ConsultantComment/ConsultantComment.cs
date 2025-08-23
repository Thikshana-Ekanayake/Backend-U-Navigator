using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace u_navigator_backend.Domain.Models.ConsultantComment;

public class ConsultantComment
{
    [BsonId, BsonRepresentation(BsonType.ObjectId)]
    [BsonElement("id")]
    public string Id { get; set; } = string.Empty;

    [BsonElement("user_id"), BsonRepresentation(BsonType.ObjectId)]
    public string UserId { get; set; } = string.Empty;

    [BsonElement("degree_id"), BsonRepresentation(BsonType.ObjectId)]
    public string DegreeId { get; set; } = string.Empty;

    [BsonElement("consultant_id"), BsonRepresentation(BsonType.ObjectId)]
    public string ConsultantId { get; set; } = string.Empty;

    [BsonElement("comment")]
    public string Comment { get; set; } = string.Empty;

    [BsonElement("active_status")]
    public string ActiveStatus { get; set; } = "active";

    [BsonElement("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [BsonElement("updated_at")] public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}