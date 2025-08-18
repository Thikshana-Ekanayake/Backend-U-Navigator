using MongoDB.Driver;
using u_navigator_backend.Domain.Models.Stream;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.Stream;

namespace u_navigator_backend.Infrastructure.Repositories.Stream
{
    public class StreamsRepository : IStreamsRepository
    {
        private readonly IMongoCollection<Streams> _streams;

        // Case-insensitive collation
        private static readonly Collation Ci = new("en", strength: CollationStrength.Secondary);

        public StreamsRepository(MongoDBContext dbContext)
        {
            _streams = dbContext.Streams;

            // Unique index on MetaCode
            var metaCodeKeys = Builders<Streams>.IndexKeys.Ascending(s => s.MetaCode);
            _streams.Indexes.CreateOne(
                new CreateIndexModel<Streams>(
                    metaCodeKeys,
                    new CreateIndexOptions
                    {
                        Unique = true,
                        Name = "ux_stream_metaCode",
                        Collation = Ci
                    }
                )
            );

            // Helpful index on Name
            var nameKeys = Builders<Streams>.IndexKeys.Ascending(s => s.Name);
            _streams.Indexes.CreateOne(
                new CreateIndexModel<Streams>(
                    nameKeys,
                    new CreateIndexOptions
                    {
                        Name = "ix_stream_name_ci",
                        Collation = Ci
                    }
                )
            );
        }

        public async Task<string> CreateAsync(Streams stream)
        {
            await _streams.InsertOneAsync(stream);
            return stream.Id;
        }

        public async Task<Streams?> GetByIdAsync(string id)
        {
            var filter = Builders<Streams>.Filter.Eq(s => s.Id, id);
            var opts = new FindOptions { Collation = Ci };
            return await _streams.Find(filter, opts).Limit(1).FirstOrDefaultAsync();
        }

        public async Task<Streams?> GetByMetaCodeAsync(string metaCode)
        {
            var filter = Builders<Streams>.Filter.Eq(s => s.MetaCode, metaCode);
            var opts = new FindOptions { Collation = Ci };
            return await _streams.Find(filter, opts).Limit(1).FirstOrDefaultAsync();
        }

        public async Task<List<Streams>> GetAllAsync(int skip = 0, int limit = 100)
        {
            var opts = new FindOptions { Collation = Ci };
            return await _streams
                .Find(Builders<Streams>.Filter.Empty, opts)
                .Skip(skip)
                .Limit(limit)
                .ToListAsync();
        }

        public async Task<bool> UpdateAsync(Streams stream)
        {
            var filter = Builders<Streams>.Filter.Eq(s => s.Id, stream.Id);
            var opts = new FindOneAndReplaceOptions<Streams>
            {
                Collation = Ci,
                ReturnDocument = ReturnDocument.After,
                IsUpsert = false
            };
            var replaced = await _streams.FindOneAndReplaceAsync(filter, stream, opts);
            return replaced is not null;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var filter = Builders<Streams>.Filter.Eq(s => s.Id, id);
            var delOpts = new DeleteOptions { Collation = Ci };
            var result = await _streams.DeleteOneAsync(filter, delOpts);
            return result.DeletedCount > 0;
        }

        public async Task<string?> GetIdByMetaCodeAsync(string metaCode)
        {
            var filter = Builders<Streams>.Filter.Eq(s => s.MetaCode, metaCode);
            var opts = new FindOptions { Collation = Ci };
            return await _streams
                .Find(filter, opts)
                .Limit(1)
                .Project(s => s.Id)
                .FirstOrDefaultAsync();
        }

        public async Task<bool> ExistsByMetaCodeAsync(string metaCode)
        {
            var filter = Builders<Streams>.Filter.Eq(s => s.MetaCode, metaCode);
            var countOpts = new CountOptions { Collation = Ci, Limit = 1 };
            var count = await _streams.CountDocumentsAsync(filter, countOpts);
            return count > 0;
        }
    }
}
