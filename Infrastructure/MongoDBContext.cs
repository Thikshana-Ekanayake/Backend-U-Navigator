using System.Formats.Asn1;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using u_navigator_backend.Domain.Models.Posts;
using u_navigator_backend.Domain.Models.University;
using u_navigator_backend.Domain.Models.User;
using u_navigator_backend.Infrastructure.Configurations;

namespace u_navigator_backend.Infrastructure
{
    public class MongoDBContext
    {
        private readonly IMongoDatabase _userDb;
        private readonly IMongoDatabase _postDb;
        private readonly IMongoDatabase _universitiesDb;


        public MongoDBContext(IOptions<MongoDBSettings> settings)
        {
            var client = new MongoClient(settings.Value.ConnectionString);
            _userDb = client.GetDatabase(settings.Value.UserDatabaseName);
            _postDb = client.GetDatabase(settings.Value.PostsDatabaseName);
            _universitiesDb = client.GetDatabase(settings.Value.UniversitiesDatabaseName);
        }

        public IMongoCollection<User> Users => _userDb.GetCollection<User>("Users");
        public IMongoCollection<Student> Students => _userDb.GetCollection<Student>("Users_Studnets");
        public IMongoCollection<Consultant> Consultants => _userDb.GetCollection<Consultant>("Users_Consultants");

        public IMongoCollection<CommunityPost> CommunityPosts => _postDb.GetCollection<CommunityPost>("CommunityPost");
        
        public IMongoCollection<University> Universities => _universitiesDb.GetCollection<University>("Universities");
    }
}
