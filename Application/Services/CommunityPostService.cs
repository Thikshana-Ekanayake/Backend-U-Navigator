// CommunityPostService.cs
using u_navigator_backend.Application.DTOs.Posts;
using u_navigator_backend.Application.Interfaces.Posts;
using u_navigator_backend.Domain.Models.Posts;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.Posts;
using u_navigator_backend.Infrastructure.Storage;

namespace u_navigator_backend.Application.Services
{
    public class CommunityPostService : ICommunityPostService
    {
        private static readonly HashSet<string> AllowedMime = new(StringComparer.OrdinalIgnoreCase)
            { "image/jpeg", "image/png", "image/webp" };

        private const long MaxBytes = 10_000_000; // 10MB

        private readonly ICommunityPostRepository _repo;
        private readonly IImageStore _imageStore;

        public CommunityPostService(ICommunityPostRepository repo, IImageStore imageStore)
        {
            _repo = repo;
            _imageStore = imageStore;
        }

        public async Task<CommunityPostDto> CreateFromFileAsync(CreateCommunityPostForm form, CancellationToken ct = default)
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

            return ToDto(saved);
        }

        public async Task<List<CommunityPostDto>> GetAllAsync()
            => (await _repo.GetAllAsync()).Select(ToDto).ToList();

        public async Task<List<CommunityPostDto>> GetByUserIdAsync(string userId)
            => (await _repo.GetByUserIdAsync(userId)).Select(ToDto).ToList();
        
        public async Task<List<CommunityPostDto>> GetByDegreeIdAsync(string degreeId)
        {
            var list = await _repo.GetByDegreeIdAsync(degreeId);
            return list.Select(ToDto).ToList();
        }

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
