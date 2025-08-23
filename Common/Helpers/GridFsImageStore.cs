// GridFsImageStore.cs
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Driver.GridFS;
using u_navigator_backend.Infrastructure;

namespace u_navigator_backend.Infrastructure.Storage
{
    public class GridFsImageStore : IImageStore
    {
        private readonly IGridFSBucket _bucket;

        public GridFsImageStore(MongoDBContext dbContext)
        {
            _bucket = dbContext.PostImagesBucket;
        }

        public async Task<string> UploadAsync(Stream stream, string fileName, string contentType, CancellationToken ct = default)
        {
            var options = new GridFSUploadOptions
            {
                Metadata = new BsonDocument
                {
                    { "contentType", contentType },
                    { "fileName", fileName }
                }
            };

            var id = await _bucket.UploadFromStreamAsync(fileName, stream, options, ct);
            return id.ToString();
        }

        public async Task<(Stream Stream, string ContentType)?> DownloadAsync(string id, CancellationToken ct = default)
        {
            if (!ObjectId.TryParse(id, out var objId))
                return null;

            try
            {
                // ✅ Correct: apply filter directly in Find
                var filter = Builders<GridFSFileInfo>.Filter.Eq("_id", objId);
                using var cursor = await _bucket.FindAsync(filter, cancellationToken: ct);
                var info = await cursor.FirstOrDefaultAsync(ct);
                if (info == null) return null;

                var outStream = new MemoryStream();
                await _bucket.DownloadToStreamAsync(objId, outStream, cancellationToken: ct);
                outStream.Position = 0;

                var contentType = info.Metadata?.GetValue("contentType", BsonNull.Value)?.AsString ?? "application/octet-stream";
                return (outStream, contentType);
            }
            catch
            {
                return null;
            }
        }


        public async Task DeleteAsync(string id, CancellationToken ct = default)
        {
            if (ObjectId.TryParse(id, out var objId))
            {
                await _bucket.DeleteAsync(objId, ct);
            }
        }
    }
}
