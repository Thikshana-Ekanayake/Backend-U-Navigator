using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace u_navigator_backend.Domain.Models.ZScore;

public class ZScore
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    // FKs (stored as ObjectId strings)
    [BsonElement("degree_id")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string DegreeId { get; set; } = string.Empty;

    [BsonElement("district_id")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string DistrictId { get; set; } = string.Empty;

    // Value + Year
    [BsonElement("score_value")]
    public double ScoreValue { get; set; }

    [BsonElement("year")]
    public int Year { get; set; }

    [BsonElement("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [BsonElement("updated_at")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}