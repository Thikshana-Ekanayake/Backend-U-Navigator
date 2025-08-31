using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace u_navigator_backend.Domain.Models.User;

public class Student
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    // FK to User collection
    [BsonElement("user_id"),   BsonRepresentation(BsonType.ObjectId)]
    public string UserId { get; set; } = string.Empty;

    // FK to Stream collection
    [BsonElement("stream_id"),   BsonRepresentation(BsonType.ObjectId)]
    public string StreamId { get; set; } = string.Empty;

    // FK to District collection
    [BsonElement("district_id"),   BsonRepresentation(BsonType.ObjectId)]
    public string DistrictId { get; set; } = string.Empty;
    // FK to District collection
    [BsonElement("z_score"),   BsonRepresentation(BsonType.ObjectId)]
    public string ZScore { get; set; } = string.Empty;

    //[BsonElement("created_at")]
    //public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    //[BsonElement("updated_at")]
    //public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}