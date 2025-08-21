using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace u_navigator_backend.Domain.Models.ConsultantQualification;

public class ConsultantQualification
{
    [BsonId, BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    [BsonElement("consultant_id"),   BsonRepresentation(BsonType.ObjectId)]
    public string ConsultantId { get; set; } = string.Empty;

    [BsonElement("university_id"),   BsonRepresentation(BsonType.ObjectId)]
    public string UniversityId { get; set; } = string.Empty;

    [BsonElement("designation")]
    public string Designation { get; set; } = string.Empty;

    [BsonElement("active_status")]
    public string ActiveStatus { get; set; } = string.Empty;

    [BsonElement("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [BsonElement("updated_at")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}