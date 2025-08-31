// CommunityPostService.cs

using System.Linq;
using u_navigator_backend.Application.DTOs.Posts;
using u_navigator_backend.Application.Interfaces.Posts;
using u_navigator_backend.Domain.Models.Posts;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.Posts;
using u_navigator_backend.Infrastructure.Storage;
using u_navigator_backend.Application.DTOs.Comment;
using u_navigator_backend.Infrastructure.Repositories._Interfaces.Comment;
using u_navigator_backend.Infrastructure.Repositories._Interfaces.Reaction;
using CommentEntity = u_navigator_backend.Domain.Models.Comment.Comment;

namespace u_navigator_backend.Application.Services
{
    public class CommunityPostService : ICommunityPostService
    {
        //     private static readonly HashSet<string> AllowedMime = new(StringComparer.OrdinalIgnoreCase)
        //         { "image/jpeg", "image/png", "image/webp" };
        //
        //     private const long MaxBytes = 10_000_000; // 10MB
        //
        //     private readonly ICommunityPostRepository _repo;
        //     private readonly IImageStore _imageStore;
        //     
        //     private readonly ICommentRepository _commentRepo;
        //     private readonly IReactionRepository _reactionRepo;
        //
        //     public CommunityPostService(ICommunityPostRepository repo, IImageStore imageStore, ICommentRepository commentRepo, IReactionRepository reactionRepo)
        //     {
        //         _repo = repo;
        //         _imageStore = imageStore;
        //         _commentRepo = commentRepo;
        //         _reactionRepo = reactionRepo;
        //     }
        //
        //     public async Task<CommunityPostDto> CreateFromFileAsync(CreateCommunityPostForm form, CancellationToken ct = default)
        //     {
        //         string? fileId = null, contentType = null;
        //         long? size = null;
        //
        //         if (form.Image is { Length: > 0 })
        //         {
        //             if (!AllowedMime.Contains(form.Image.ContentType))
        //                 throw new InvalidOperationException("Unsupported image type. Allowed: jpeg, png, webp.");
        //             if (form.Image.Length > MaxBytes)
        //                 throw new InvalidOperationException("Image too large. Max 10MB.");
        //
        //             contentType = form.Image.ContentType;
        //             size = form.Image.Length;
        //
        //             var safeName = Path.GetFileName(form.Image.FileName);
        //             await using var read = form.Image.OpenReadStream();
        //             fileId = await _imageStore.UploadAsync(read, safeName, contentType, ct);
        //         }
        //
        //         var entity = new CommunityPost
        //         {
        //             UserId = form.UserId,
        //             DegreeId = form.DegreeId,
        //             Caption = form.Caption,
        //             PostType = form.PostType,
        //             ActiveStatus = form.ActiveStatus,
        //             ImageFileId = fileId,
        //             ImageContentType = contentType,
        //             ImageSize = size
        //         };
        //
        //         var id = await _repo.CreateAsync(entity);
        //         var saved = await _repo.GetByIdAsync(id) ?? entity;
        //
        //         return ToDto(saved);
        //     }
        //
        //     public async Task<List<CommunityPostDto>> GetAllAsync()
        //         => (await _repo.GetAllAsync()).Select(ToDto).ToList();
        //     
        //     public async Task<List<CommunityPostDto>> GetByUserIdAsync(string userId)
        //         => (await _repo.GetByUserIdAsync(userId)).Select(ToDto).ToList();
        //     
        //     public async Task<List<CommunityPostDto>> GetByDegreeIdAsync(string degreeId)
        //     {
        //         var list = await _repo.GetByDegreeIdAsync(degreeId);
        //         return list.Select(ToDto).ToList();
        //     }
        //     
        //     private async Task<List<CommunityPostDto>> BuildDtosAsync(List<CommunityPost> posts)
        //     {
        //         var tasks = posts.Select(BuildDtoAsync);
        //         var results = await Task.WhenAll(tasks);
        //         return results.ToList();
        //     }
        //     
        //     
        //     // Helpers
        //
        //     private async Task<CommunityPostDto> BuildDtoAsync(CommunityPost p)
        //     {
        //         // fetch comments for this post
        //         var comments = await _commentRepo.GetByPostIdAsync(p.Id);
        //         var commentDtos = comments.Select(MapComment).ToList();
        //
        //         // count reactions for this post
        //         var reactions = await _reactionRepo.GetByPostIdAsync(p.Id);
        //         var reactionCount = reactions?.Count ?? 0;
        //
        //         // base post dto
        //         var dto = ToDto(p);
        //         dto.Comments = commentDtos;
        //         dto.ReactionCount = reactionCount;
        //         return dto;
        //     }
        //
        //     private static CommentDto MapComment(CommentEntity c) => new()
        //     {
        //         Id = c.Id,
        //         UserId = c.UserId,
        //         PostId = c.PostId,
        //         CommentText = c.CommentText,
        //         ActiveStatus = c.ActiveStatus,
        //         CreatedAt = c.CreatedAt,
        //         UpdatedAt = c.UpdatedAt
        //     };
        //
        //
        //     private static CommunityPostDto ToDto(CommunityPost p) => new()
        //     {
        //         Id = p.Id,
        //         UserId = p.UserId,
        //         DegreeId = p.DegreeId,
        //         Caption = p.Caption,
        //         PostType = p.PostType,
        //         ImageFileId = p.ImageFileId,
        //         ImageUrl = p.ImageFileId is null ? null : $"/api/communityPost/image/{p.ImageFileId}",
        //         ImageContentType = p.ImageContentType,
        //         ImageSize = p.ImageSize,
        //         ActiveStatus = p.ActiveStatus,
        //         CreatedAt = p.CreatedAt,
        //         UpdatedAt = p.UpdatedAt
        //     };
        // }

        private static readonly HashSet<string> AllowedMime = new(StringComparer.OrdinalIgnoreCase)
            { "image/jpeg", "image/png", "image/webp" };

        private const long MaxBytes = 10_000_000; // 10MB

        private readonly ICommunityPostRepository _repo;
        private readonly IImageStore _imageStore;
        private readonly ICommentRepository _commentRepo;
        private readonly IReactionRepository _reactionRepo;

        public CommunityPostService(
            ICommunityPostRepository repo,
            IImageStore imageStore,
            ICommentRepository commentRepo,
            IReactionRepository reactionRepo)
        {
            _repo = repo;
            _imageStore = imageStore;
            _commentRepo = commentRepo;
            _reactionRepo = reactionRepo;
        }

        public async Task<CommunityPostDto> CreateFromFileAsync(CreateCommunityPostForm form,
            CancellationToken ct = default)
        {
            string? fileId = null, contentType = null;
            long? size = null;

            if (form.Image is { Length: > 0 })
            {
                if (!AllowedMime.Contains(form.Image.ContentType))
                    throw new InvalidOperationException("Unsupported image type. Allowed: jpeg, png, webp.");
                if (form.Image.Length > MaxBytes)
                    throw new InvalidOperationException("Image too large. Max 10MB.");

                contentType = form.Image.ContentType;
                size = form.Image.Length;

                var safeName = Path.GetFileName(form.Image.FileName);
                await using var read = form.Image.OpenReadStream();
                fileId = await _imageStore.UploadAsync(read, safeName, contentType, ct);
            }

            var entity = new CommunityPost
            {
                UserId = form.UserId,
                DegreeId = form.DegreeId,
                Caption = form.Caption,
                PostType = form.PostType,
                ActiveStatus = form.ActiveStatus,
                ImageFileId = fileId,
                ImageContentType = contentType,
                ImageSize = size
            };

            var id = await _repo.CreateAsync(entity);
            var saved = await _repo.GetByIdAsync(id) ?? entity;

            // return enriched DTO with comments + reactionCount
            return await BuildDtoAsync(saved);
        }

        public async Task<List<CommunityPostDto>> GetAllAsync()
        {
            var posts = await _repo.GetAllAsync();
            return await BuildDtosAsync(posts);
        }

        public async Task<List<CommunityPostDto>> GetByUserIdAsync(string userId)
        {
            var posts = await _repo.GetByUserIdAsync(userId);
            return await BuildDtosAsync(posts);
        }

        public async Task<List<CommunityPostDto>> GetByDegreeIdAsync(string degreeId)
        {
            var posts = await _repo.GetByDegreeIdAsync(degreeId);
            return await BuildDtosAsync(posts);
        }

        // ---------- helpers ----------

        private async Task<List<CommunityPostDto>> BuildDtosAsync(List<CommunityPost> posts)
        {
            var tasks = posts.Select(BuildDtoAsync);
            var results = await Task.WhenAll(tasks);
            return results.ToList();
        }

        private async Task<CommunityPostDto> BuildDtoAsync(CommunityPost p)
        {
            // fetch comments for this post
            var comments = await _commentRepo.GetByPostIdAsync(p.Id) ?? new List<CommentEntity>();
            var commentDtos = comments.Select(MapComment).ToList();

            // count reactions for this post
            var reactions = await _reactionRepo.GetByPostIdAsync(p.Id);
            var reactionCount = reactions?.Count() ?? 0; // works for IEnumerable or List

            // base post dto
            var dto = ToDto(p);
            dto.Comments = commentDtos;
            dto.ReactionCount = reactionCount;
            return dto;
        }

        private static CommentDto MapComment(CommentEntity c) => new()
        {
            Id = c.Id,
            UserId = c.UserId,
            PostId = c.PostId,
            CommentText = c.CommentText,
            ActiveStatus = c.ActiveStatus,
            CreatedAt = c.CreatedAt,
            UpdatedAt = c.UpdatedAt
        };

        private static CommunityPostDto ToDto(CommunityPost p) => new()
        {
            Id = p.Id,
            UserId = p.UserId,
            DegreeId = p.DegreeId,
            Caption = p.Caption,
            PostType = p.PostType,
            ImageFileId = p.ImageFileId,
            ImageUrl = p.ImageFileId is null ? null : $"/api/communityPost/image/{p.ImageFileId}",
            ImageContentType = p.ImageContentType,
            ImageSize = p.ImageSize,
            ActiveStatus = p.ActiveStatus,
            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt
        };
    }
}