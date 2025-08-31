using Microsoft.AspNetCore.Http;

namespace u_navigator_backend.Application.Interfaces.User
{
    public interface IUserGeneralService
    {
        Task<(string fileId, string contentType, long size, string publicUrl)>
            UploadProfileImageAsync(string userId, IFormFile image, CancellationToken ct = default);

        Task<bool> DeleteProfileImageAsync(string userId, CancellationToken ct = default);
    }
}
