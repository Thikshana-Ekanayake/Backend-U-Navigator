using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace u_navigator_backend.Domain.Models.User
{
    public class UserGeneral
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;

        [BsonElement("user_id")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string UserId { get; set; } = string.Empty; // Reference to User collection

        [BsonElement("first_name")]
        public string FirstName { get; set; } = string.Empty;

        [BsonElement("last_name")]
        public string LastName { get; set; } = string.Empty;

        [BsonElement("date_of_birth")]
        public DateTime? DateOfBirth { get; set; }

        [BsonElement("contact_number")]
        public string ContactNumber { get; set; } = string.Empty;

        [BsonElement("nic")]
        public string? NIC { get; set; } = string.Empty;

        // + add at the end of the class
        [BsonElement("profile_image_file_id")]
        public string? ProfileImageFileId { get; set; }

        [BsonElement("profile_image_url")]
        public string? ProfileImageUrl { get; set; } // e.g., /api/user/profile-image/{id}

        [BsonElement("profile_image_content_type")]
        public string? ProfileImageContentType { get; set; }

        [BsonElement("profile_image_size")]
        public long? ProfileImageSize { get; set; }



    }
}
