using u_navigator_backend.Application.Interfaces.User;
using u_navigator_backend.Infrastructure.Repositories._Interfaces.User;
using u_navigator_backend.Infrastructure.Storage;

namespace u_navigator_backend.Application.Services
{
    public class UserGeneralService : IUserGeneralService
    {
        private static readonly HashSet<string> AllowedMime = new(StringComparer.OrdinalIgnoreCase)
            { "image/jpeg", "image/png", "image/webp" };
        private const long MaxBytes = 10_000_000; // 10MB

        private readonly IUserGeneralRepository _userGeneralRepo;
        private readonly IProfileImageStore _imageStore;

        public UserGeneralService(IUserGeneralRepository userGeneralRepo, IProfileImageStore imageStore)
        {
            _userGeneralRepo = userGeneralRepo;
            _imageStore = imageStore;
        }

        public async Task<(string fileId, string contentType, long size, string publicUrl)>
            UploadProfileImageAsync(string userId, IFormFile image, CancellationToken ct = default)
        {
            if (image is null || image.Length == 0)
                throw new ArgumentException("No file received.", nameof(image));

            if (image.Length > MaxBytes)
                throw new InvalidOperationException("Image exceeds the 10MB size limit.");

            if (!AllowedMime.Contains(image.ContentType))
                throw new InvalidOperationException("Unsupported image type. Use JPEG/PNG/WEBP.");

            // filename hint — helps you recognize profile images in bucket
            var safeName = $"profile_{userId}_{DateTime.UtcNow:yyyyMMdd_HHmmss}_{image.FileName}";
            string fileId;
            await using (var stream = image.OpenReadStream())
            {
                fileId = await _imageStore.UploadAsync(stream, safeName, image.ContentType, ct);
            }

            var publicUrl = $"/api/user/profile-image/{fileId}";

            var ok = await _userGeneralRepo.UpdateProfileImageAsync(
                userId, fileId, image.ContentType, image.Length, publicUrl);

            if (!ok)
                throw new InvalidOperationException("Failed to update user general with profile image metadata.");

            return (fileId, image.ContentType, image.Length, publicUrl);
        }

        public async Task<bool> DeleteProfileImageAsync(string userId, CancellationToken ct = default)
        {
            // Clear metadata (we won’t delete the GridFS file here to keep things simple/atomic;
            // you can add a lookup + delete if you prefer strict cleanup.)
            return await _userGeneralRepo.RemoveProfileImageAsync(userId);
        }
    }
}
