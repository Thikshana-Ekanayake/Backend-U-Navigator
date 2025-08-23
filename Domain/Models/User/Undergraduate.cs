using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace u_navigator_backend.Domain.Models.User
{
    public class Undergraduate
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;

        [BsonElement("user_id")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string UserId { get; set; } = string.Empty; // Reference to User collection

        [BsonElement("university_id"),   BsonRepresentation(BsonType.ObjectId)]
        public string UniversityId { get; set; } = string.Empty;
        
        [BsonElement("faculty_id"),   BsonRepresentation(BsonType.ObjectId)]
        public string FacultyId { get; set; } = string.Empty;

        [BsonElement("degree_id"),   BsonRepresentation(BsonType.ObjectId)]
        public string DegreeId { get; set; } = string.Empty;

        [BsonElement("universityEmail")]
        public string UniversityEmail { get; set; } = string.Empty;
    }
}
