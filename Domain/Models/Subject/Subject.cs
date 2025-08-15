using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace u_navigator_backend.Domain.Models.Subject;

public class Subject
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; }

    // Unique,readable key (e.g., "CS101", "STAT2001")
    [BsonElement("metaCode")]
    public string MetaCode { get; set; }

    [BsonElement("name")]
    public string Name { get; set; }

    // e.g.,AL/OL.
    [BsonElement("subjectType")]
    public string SubjectType { get; set; }
    
    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [BsonElement("updatedAt")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}