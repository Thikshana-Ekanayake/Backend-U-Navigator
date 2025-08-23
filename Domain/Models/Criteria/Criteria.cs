using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace u_navigator_backend.Domain.Models.Criteria;

public class Criteria
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = default!;

    [BsonElement("degree_id"),   BsonRepresentation(BsonType.ObjectId)] public string DegreeId { get; set; } = default!;

    [BsonElement("subject_id"),   BsonRepresentation(BsonType.ObjectId)] public string SubjectId { get; set; } = default!;

    [BsonElement("result_id"),   BsonRepresentation(BsonType.ObjectId)] public string ResultId { get; set; } = default!;

    [BsonElement("is_mandatory")] public bool IsMandatory { get; set; }

    [BsonElement("created_at")] public DateTime CreatedAt { get; set; }

    [BsonElement("updated_at")] public DateTime UpdatedAt { get; set; }
}