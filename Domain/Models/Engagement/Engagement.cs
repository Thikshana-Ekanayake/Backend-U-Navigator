using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace u_navigator_backend.Domain.Models.Engagement;

public class Engagement
{
    [BsonId, BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    [BsonElement("degree_id"),   BsonRepresentation(BsonType.ObjectId)]
    public string DegreeId { get; set; } = string.Empty;

    [BsonElement("undergraduate_id"),   BsonRepresentation(BsonType.ObjectId)]
    public string UndergraduateId { get; set; } = string.Empty;

    [BsonElement("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [BsonElement("updated_at")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}