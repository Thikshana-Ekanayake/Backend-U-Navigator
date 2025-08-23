// IImageStore.cs
using System.Threading;
using System.Threading.Tasks;

namespace u_navigator_backend.Infrastructure.Storage
{
    public interface IImageStore
    {
        Task<string> UploadAsync(Stream stream, string fileName, string contentType, CancellationToken ct = default);
        Task<(Stream Stream, string ContentType)?> DownloadAsync(string id, CancellationToken ct = default);
        Task DeleteAsync(string id, CancellationToken ct = default);
    }
}
