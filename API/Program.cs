using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Driver;
using System.Security.Authentication;
using System.Text;
using u_navigator_backend.Application.Interfaces;
using u_navigator_backend.Application.Interfaces.Auth;
using u_navigator_backend.Application.Interfaces.Comment;
using u_navigator_backend.Application.Interfaces.ConsultantComment;
using u_navigator_backend.Application.Interfaces.ConsultantQualification;
using u_navigator_backend.Application.Interfaces.Criteria;
using u_navigator_backend.Application.Interfaces.Degree;
using u_navigator_backend.Application.Interfaces.District;
using u_navigator_backend.Application.Interfaces.Engagement;
using u_navigator_backend.Application.Interfaces.Faculty;
using u_navigator_backend.Application.Interfaces.Interest;
using u_navigator_backend.Application.Interfaces.Posts;
using u_navigator_backend.Application.Interfaces.Reaction;
using u_navigator_backend.Application.Interfaces.Result;
using u_navigator_backend.Application.Interfaces.Stream;
using u_navigator_backend.Application.Interfaces.StudentSubjectResult;
using u_navigator_backend.Application.Interfaces.Subject;
using u_navigator_backend.Application.Interfaces.SubjectStream;
using u_navigator_backend.Application.Interfaces.University;
using u_navigator_backend.Application.Interfaces.User;
using u_navigator_backend.Application.Interfaces.ZScore;
using u_navigator_backend.Application.Services;
using u_navigator_backend.Infrastructure;
using u_navigator_backend.Infrastructure.Configurations;
using u_navigator_backend.Infrastructure.Repositories;
using u_navigator_backend.Infrastructure.Repositories._Interfaces.Comment;
using u_navigator_backend.Infrastructure.Repositories._Interfaces.ConsultantComment;
using u_navigator_backend.Infrastructure.Repositories._Interfaces.ConsultantQualification;
using u_navigator_backend.Infrastructure.Repositories._Interfaces.Engagement;
using u_navigator_backend.Infrastructure.Repositories._Interfaces.Interest;
using u_navigator_backend.Infrastructure.Repositories._Interfaces.Reaction;
using u_navigator_backend.Infrastructure.Repositories._Interfaces.StudentSubjectResult;
using u_navigator_backend.Infrastructure.Repositories._Interfaces.User;
using u_navigator_backend.Infrastructure.Repositories._Interfaces.ZScore;
using u_navigator_backend.Infrastructure.Repositories.Comment;
using u_navigator_backend.Infrastructure.Repositories.ConsultantComment;
using u_navigator_backend.Infrastructure.Repositories.ConsultantQualification;
using u_navigator_backend.Infrastructure.Repositories.Criteria;
using u_navigator_backend.Infrastructure.Repositories.Degree;
using u_navigator_backend.Infrastructure.Repositories.District;
using u_navigator_backend.Infrastructure.Repositories.Engagement;
using u_navigator_backend.Infrastructure.Repositories.Faculty;
using u_navigator_backend.Infrastructure.Repositories.Interest;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.Criteria;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.Degree;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.District;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.Faculty;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.Posts;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.Result;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.Stream;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.Subject;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.SubjectStream;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.University;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.User;
using u_navigator_backend.Infrastructure.Repositories.Posts;
using u_navigator_backend.Infrastructure.Repositories.Reaction;
using u_navigator_backend.Infrastructure.Repositories.Result;
using u_navigator_backend.Infrastructure.Repositories.Stream;
using u_navigator_backend.Infrastructure.Repositories.StudentSubjectResult;
using u_navigator_backend.Infrastructure.Repositories.Subject;
using u_navigator_backend.Infrastructure.Repositories.SubjectStream;
using u_navigator_backend.Infrastructure.Repositories.University;
using u_navigator_backend.Infrastructure.Repositories.User;
using u_navigator_backend.Infrastructure.Repositories.ZScore;
using u_navigator_backend.Infrastructure.Storage;


var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddJsonFile("API/appsettings.json", optional: false, reloadOnChange: true);

builder.Services.AddCors(options =>
{
    options.AddPolicy("Dev", policy =>
        policy
            .AllowAnyHeader()
            .AllowAnyMethod()
            .SetIsOriginAllowed(_ => true)   // allow all origins in DEV
                                             // .AllowCredentials()           // only if you use cookies/SignalR
    );
});



// Configure MongoDB settings
builder.Services.Configure<MongoDBSettings>(builder.Configuration.GetSection("MongoDB"));
builder.Services.AddSingleton<MongoDBContext>();

// JWT Authentication
var key = Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!);
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(key)
        };
    });

builder.Services.AddAuthorization();

//GridFS Image Store
builder.Services.AddSingleton<IImageStore, GridFsImageStore>();
builder.Services.AddSingleton<IProfileImageStore, GridFsProfileImageStore>();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Register dependencies
builder.Services.AddSingleton<IUserRepository, UserRepository>();
builder.Services.AddSingleton<IUserGeneralRepository, UserGeneralRepository>();
builder.Services.AddSingleton<IUndergraduateRepository, UndergraduateRepository>();
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddSingleton<IConsultantRepository, ConsultantRepository>();


builder.Services.AddScoped<ICommunityPostRepository, CommunityPostRepository>();


builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IUserGeneralService, UserGeneralService>();


builder.Services.AddScoped<IUniversityRepository, UniversityRepository>();
builder.Services.AddScoped<IUniversityService, UniversityService>();

builder.Services.AddScoped<IFacultyRepository, FacultyRepository>();
builder.Services.AddScoped<IFacultyService, FacultyService>();

builder.Services.AddScoped<IDegreeRepository, DegreeRepository>();
builder.Services.AddScoped<IDegreeService, DegreeService>();

builder.Services.AddScoped<ISubjectRepository, SubjectRepository>();
builder.Services.AddScoped<ISubjectService, SubjectService>();

builder.Services.AddScoped<IStreamsRepository, StreamsRepository>();
builder.Services.AddScoped<IStreamsService, StreamsService>();

builder.Services.AddScoped<ISubjectStreamRepository, SubjectStreamRepository>();
builder.Services.AddScoped<ISubjectStreamService, SubjectStreamService>();

builder.Services.AddScoped<IResultsRepository, ResultsRepository>();
builder.Services.AddScoped<IResultsService, ResultsService>();

builder.Services.AddScoped<ICriteriaRepository, CriteriaRepository>();
builder.Services.AddScoped<ICriteriaService, CriteriaService>();

builder.Services.AddScoped<IDistrictRepository, DistrictRepository>();
builder.Services.AddScoped<IDistrictService, DistrictService>();

builder.Services.AddScoped<IZScoreRepository, ZScoreRepository>();
builder.Services.AddScoped<IZScoreService, ZScoreService>();

builder.Services.AddScoped<IStudentSubjectResultRepository, StudentSubjectResultRepository>();
builder.Services.AddScoped<IStudentSubjectResultService, StudentSubjectResultService>();

builder.Services.AddScoped<IConsultantQualificationRepository, ConsultantQualificationRepository>();
builder.Services.AddScoped<IConsultantQualificationService, ConsultantQualificationService>();

builder.Services.AddScoped<IInterestRepository, InterestRepository>();
builder.Services.AddScoped<IInterestService, InterestService>();

builder.Services.AddScoped<IEngagementRepository, EngagementRepository>();
builder.Services.AddScoped<IEngagementService, EngagementService>();

builder.Services.AddScoped<IReactionRepository, ReactionRepository>();
builder.Services.AddScoped<IReactionService, ReactionService>();

builder.Services.AddScoped<IConsultantCommentRepository, ConsultantCommentRepository>();
builder.Services.AddScoped<IConsultantCommentService, ConsultantCommentService>();

builder.Services.AddScoped<ICommentRepository, CommentRepository>();
builder.Services.AddScoped<ICommentService, CommentService>();

//var uploadsRoot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
//Directory.CreateDirectory(uploadsRoot);

//// DI for storage (local filesystem)
//builder.Services.AddSingleton<IObjectStorage>(_ => new FileSystemObjectStorage(uploadsRoot, "/uploads"));

builder.Services.AddScoped<ICommunityPostRepository, CommunityPostRepository>();
builder.Services.AddScoped<ICommunityPostService, CommunityPostService>();




var app = builder.Build();

app.UseCors("Dev");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();

// Enable Authentication and Authorization
app.UseAuthentication();
app.UseAuthorization();

app.Run();