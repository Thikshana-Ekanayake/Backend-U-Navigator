using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace u_navigator_backend.Domain.Models.Degree;

public class Degree
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; }

    // FK → Faculty
    [BsonRepresentation(BsonType.ObjectId)]
    public string FacultyId { get; set; }

    public string Name { get; set; }        // e.g. “BSc Engineering”
    public string UniCode { get; set; }     // ER: uni_code
    public string Description { get; set; }
    public string OlCriteriaDescription { get; set; }
    public string AlCriteriaDescription { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}