using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace u_navigator_backend.Domain.Models.User
{
    public class Consultant
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;

        [BsonElement("user_id")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string UserId { get; set; } = string.Empty;
        
        [BsonElement("consultant_university_id"),   BsonRepresentation(BsonType.ObjectId)]
        public string ConsultantUniversityId { get; set; } = string.Empty;// Reference to User collection

        [BsonElement("consultant_university_mail")]
        public string ConsultantUniversityMail { get; set; } = string.Empty;

    }
}
