using System.Formats.Asn1;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MongoDB.Driver.GridFS;
using u_navigator_backend.Domain.Models.Comment;
using u_navigator_backend.Domain.Models.ConsultantComment;
using u_navigator_backend.Domain.Models.ConsultantQualification;
using u_navigator_backend.Domain.Models.Criteria;
using u_navigator_backend.Domain.Models.Degree;
using u_navigator_backend.Domain.Models.District;
using u_navigator_backend.Domain.Models.Engagement;
using u_navigator_backend.Domain.Models.Faculty;
using u_navigator_backend.Domain.Models.Interest;
using u_navigator_backend.Domain.Models.Posts;
using u_navigator_backend.Domain.Models.Reaction;
using u_navigator_backend.Domain.Models.Result;
using u_navigator_backend.Domain.Models.Stream;
using u_navigator_backend.Domain.Models.StudentSubjectResult;
using u_navigator_backend.Domain.Models.Subject;
using u_navigator_backend.Domain.Models.SubjectStream;
using u_navigator_backend.Domain.Models.University;
using u_navigator_backend.Domain.Models.User;
using u_navigator_backend.Domain.Models.ZScore;
using u_navigator_backend.Infrastructure.Configurations;

namespace u_navigator_backend.Infrastructure
{
    public class MongoDBContext
    {
        private readonly IMongoDatabase _userDb;
        private readonly IMongoDatabase _postDb;
        private readonly IMongoDatabase _degreeDataDb;
        private readonly IMongoDatabase _resultDataDb;

        private readonly GridFSBucket _postImagesBucket;
        // 🔹 ADD THIS: bucket for user profile images (lives in Users DB)
        private readonly GridFSBucket _profileImagesBucket;



        public MongoDBContext(IOptions<MongoDBSettings> settings)
        {
            var client = new MongoClient(settings.Value.ConnectionString);
            _userDb = client.GetDatabase(settings.Value.UserDatabaseName);
            _postDb = client.GetDatabase(settings.Value.PostsDatabaseName);
            _degreeDataDb = client.GetDatabase(settings.Value.DegreeDataDatabaseName);
            _resultDataDb = client.GetDatabase(settings.Value.ResultDataDatabaseName);

            _postImagesBucket = new GridFSBucket(_postDb, new GridFSBucketOptions
            {
                BucketName = "post_images", // collections: post_images.files / post_images.chunks
                ChunkSizeBytes = 255 * 1024
            });

            _profileImagesBucket = new GridFSBucket(_userDb, new GridFSBucketOptions
            {
                BucketName = "profile_images", // profile_images.files / profile_images.chunks in Users DB
                ChunkSizeBytes = 255 * 1024
            });

        }

        // 🔹 ADD THIS property
        public IGridFSBucket ProfileImagesBucket => _profileImagesBucket;
        public IGridFSBucket PostImagesBucket => _postImagesBucket;

        public IMongoCollection<User> Users => _userDb.GetCollection<User>("Users");
        public IMongoCollection<UserGeneral> UsersGeneral => _userDb.GetCollection<UserGeneral>("Users_General");
        public IMongoCollection<Undergraduate> Undergraduates => _userDb.GetCollection<Undergraduate>("Users_Undergraduates");
        public IMongoCollection<Consultant> Consultants => _userDb.GetCollection<Consultant>("Users_Consultants");
        public IMongoCollection<Student> Students => _userDb.GetCollection<Student>("Users_Students");
        public IMongoCollection<ConsultantQualification> ConsultantQualifications => _userDb.GetCollection<ConsultantQualification>("Consultant_Qualification");

        public IMongoCollection<CommunityPost> CommunityPosts => _postDb.GetCollection<CommunityPost>("Community_Posts");
        public IMongoCollection<Comment> Comments => _postDb.GetCollection<Comment>("Comments");
        public IMongoCollection<Reaction> Reactions => _postDb.GetCollection<Reaction>("Reactions");
        public IMongoCollection<ConsultantComment> ConsultantComments => _postDb.GetCollection<ConsultantComment>("ConsultantComments");

        public IMongoCollection<University> Universities => _degreeDataDb.GetCollection<University>("Universities");
        public IMongoCollection<Faculty>? Faculties => _degreeDataDb.GetCollection<Faculty>("Faculties");
        public IMongoCollection<Degree> Degrees => _degreeDataDb.GetCollection<Degree>("Degrees");
        public IMongoCollection<District> Districts => _degreeDataDb.GetCollection<District>("Districts");
        public IMongoCollection<Engagement> Engagements => _degreeDataDb.GetCollection<Engagement>("Engagements");
        public IMongoCollection<Interest> Interests => _degreeDataDb.GetCollection<Interest>("Interests");
        
        public IMongoCollection<Subject> Subjects =>  _resultDataDb.GetCollection<Subject>("Subjects");
        public IMongoCollection<Streams> Streams =>  _resultDataDb.GetCollection<Streams>("Streams");
        public IMongoCollection<SubjectStream> SubjectStreams =>  _resultDataDb.GetCollection<SubjectStream>("Subject_Streams");
        public IMongoCollection<EResults> Results =>  _resultDataDb.GetCollection<EResults>("Results");
        public IMongoCollection<Criteria> Criteria =>  _resultDataDb.GetCollection<Criteria>("Criteria");
        public IMongoCollection<ZScore> ZScores =>  _resultDataDb.GetCollection<ZScore>("ZScores");
        public IMongoCollection<StudentSubjectResult> StudentSubjectResults =>  _resultDataDb.GetCollection<StudentSubjectResult>("StudentSubjectResults");
    }
}
