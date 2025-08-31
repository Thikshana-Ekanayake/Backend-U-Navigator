using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Driver.GridFS;

namespace u_navigator_backend.Infrastructure.Storage
{
    public interface IProfileImageStore
    {
        Task<string> UploadAsync(Stream stream, string fileName, string contentType, CancellationToken ct = default);
        Task<(Stream Stream, string ContentType)?> DownloadAsync(string id, CancellationToken ct = default);
        Task DeleteAsync(string id, CancellationToken ct = default);
    }

    public class GridFsProfileImageStore : IProfileImageStore
    {
        private readonly IGridFSBucket _bucket;
        private readonly IMongoDatabase _db; // optional if you need extra queries

        public GridFsProfileImageStore(MongoDBContext ctx)
        {
            _bucket = ctx.ProfileImagesBucket; // 🔹 Users DB bucket
        }

        public async Task<string> UploadAsync(Stream stream, string fileName, string contentType, CancellationToken ct = default)
        {
            var id = await _bucket.UploadFromStreamAsync(fileName, stream,
                new GridFSUploadOptions
                {
                    Metadata = new BsonDocument { { "contentType", contentType } }
                }, ct);
            return id.ToString();
        }

        public async Task<(Stream Stream, string ContentType)?> DownloadAsync(string id, CancellationToken ct = default)
        {
            try
            {
                var objectId = ObjectId.Parse(id);
                var ms = new MemoryStream();
                await _bucket.DownloadToStreamAsync(objectId, ms, cancellationToken: ct);
                ms.Position = 0;

                var cursor = await _bucket.FindAsync(
                    Builders<GridFSFileInfo>.Filter.Eq(f => f.Id, objectId), cancellationToken: ct);
                var file = await cursor.FirstOrDefaultAsync(ct);
                var contentType = file?.Metadata?["contentType"]?.AsString ?? "application/octet-stream";
                return (ms, contentType);
            }
            catch
            {
                return null;
            }
        }

        public async Task DeleteAsync(string id, CancellationToken ct = default)
        {
            var objectId = ObjectId.Parse(id);
            await _bucket.DeleteAsync(objectId, ct);
        }
    }
}
