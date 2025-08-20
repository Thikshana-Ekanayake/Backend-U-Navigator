using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace u_navigator_backend.Domain.Models.StudentSubjectResult;

public class StudentSubjectResult
{
    [BsonId, BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    [BsonElement("student_id")]
    public string StudentId { get; set; } = string.Empty;

    [BsonElement("subject_id")]
    public string SubjectId { get; set; } = string.Empty;

    [BsonElement("result_id")]
    public string ResultId { get; set; } = string.Empty;

    [BsonElement("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [BsonElement("updated_at")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}