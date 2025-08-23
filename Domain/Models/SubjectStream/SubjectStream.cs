using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace u_navigator_backend.Domain.Models.SubjectStream;

public class SubjectStream
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = default!;

    [BsonElement("subject_id"),   BsonRepresentation(BsonType.ObjectId)]
    public string SubjectId { get; set; } = default!;

    [BsonElement("stream_id"),   BsonRepresentation(BsonType.ObjectId)]
    public string StreamId { get; set; } = default!;

    [BsonElement("created_at")]
    public DateTime CreatedAt { get; set; }

    [BsonElement("updated_at")]
    public DateTime UpdatedAt { get; set; }
}