using System.Formats.Asn1;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using u_navigator_backend.Domain.Models.Degree;
using u_navigator_backend.Domain.Models.Faculty;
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
        private readonly IMongoDatabase _degreeDataDb;
        private readonly IMongoDatabase _facultiesDb;
        private readonly IMongoDatabase _degreeDb;


        public MongoDBContext(IOptions<MongoDBSettings> settings)
        {
            var client = new MongoClient(settings.Value.ConnectionString);
            _userDb = client.GetDatabase(settings.Value.UserDatabaseName);
            _postDb = client.GetDatabase(settings.Value.PostsDatabaseName);
            _degreeDataDb = client.GetDatabase(settings.Value.DegreeDataDatabaseName);
            _universitiesDb = client.GetDatabase(settings.Value.UniversitiesDatabaseName);
            _facultiesDb = client.GetDatabase(settings.Value.FacultiesDatabaseName);
            _degreeDb = client.GetDatabase(settings.Value.DegreesDatabaseName);
        }

        public IMongoCollection<User> Users => _userDb.GetCollection<User>("Users");
        public IMongoCollection<Student> Students => _userDb.GetCollection<Student>("Users_Studnets");
        public IMongoCollection<Consultant> Consultants => _userDb.GetCollection<Consultant>("Users_Consultants");

        public IMongoCollection<CommunityPost> CommunityPosts => _postDb.GetCollection<CommunityPost>("CommunityPost");

        public IMongoCollection<University> Universities => _degreeDataDb.GetCollection<University>("Universities");
        public IMongoCollection<Faculty>? Faculties => _degreeDataDb.GetCollection<Faculty>("Faculties");
        public IMongoCollection<Degree> Degrees => _degreeDataDb.GetCollection<Degree>("Degrees");
    }
}
