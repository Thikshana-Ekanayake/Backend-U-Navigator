using MongoDB.Driver;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.SubjectStream;

namespace u_navigator_backend.Infrastructure.Repositories.SubjectStream;

public class SubjectStreamRepository : ISubjectStreamRepository
{
    private readonly IMongoCollection<Domain.Models.SubjectStream.SubjectStream> _subjectStreams;

    public SubjectStreamRepository(MongoDBContext dbContext)
    {
        _subjectStreams = dbContext.SubjectStreams;

        // Unique compound index: (subject_id, stream_id)
        var keys = Builders<Domain.Models.SubjectStream.SubjectStream>.IndexKeys
            .Ascending(x => x.SubjectId)
            .Ascending(x => x.StreamId);

        _subjectStreams.Indexes.CreateOne(
            new CreateIndexModel<Domain.Models.SubjectStream.SubjectStream>(
                keys,
                new CreateIndexOptions
                {
                    Unique = true,
                    Name = "ux_subject_stream_subjectid_streamid"
                }
            )
        );
    }

    public async Task<string> CreateAsync(Domain.Models.SubjectStream.SubjectStream entity)
    {
        await _subjectStreams.InsertOneAsync(entity);
        return entity.Id;
    }

    public async Task<Domain.Models.SubjectStream.SubjectStream?> GetByIdAsync(string id)
    {
        var filter = Builders<Domain.Models.SubjectStream.SubjectStream>.Filter.Eq(x => x.Id, id);
        return await _subjectStreams.Find(filter).Limit(1).FirstOrDefaultAsync();
    }

    public async Task<List<Domain.Models.SubjectStream.SubjectStream>> GetAllAsync(int skip = 0, int limit = 100)
    {
        return await _subjectStreams
            .Find(Builders<Domain.Models.SubjectStream.SubjectStream>.Filter.Empty)
            .Skip(skip)
            .Limit(limit)
            .ToListAsync();
    }

    public async Task<List<string>> GetSubjectIdsByStreamIdAsync(string streamId)
    {
        var filter = Builders<Domain.Models.SubjectStream.SubjectStream>.Filter.Eq(x => x.StreamId, streamId);
        // old driver style: project then ToList
        var ids = await _subjectStreams
            .Find(filter)
            .Project(x => x.SubjectId)
            .ToListAsync();

        return ids.Distinct().ToList();
    }

    public async Task<List<string>> GetStreamIdsBySubjectIdAsync(string subjectId)
    {
        var filter = Builders<Domain.Models.SubjectStream.SubjectStream>.Filter.Eq(x => x.SubjectId, subjectId);
        var ids = await _subjectStreams
            .Find(filter)
            .Project(x => x.StreamId)
            .ToListAsync();

        return ids.Distinct().ToList();
    }

    public async Task<bool> UpdateAsync(Domain.Models.SubjectStream.SubjectStream entity)
    {
        var filter = Builders<Domain.Models.SubjectStream.SubjectStream>.Filter.Eq(x => x.Id, entity.Id);
        var opts = new FindOneAndReplaceOptions<Domain.Models.SubjectStream.SubjectStream>
        {
            ReturnDocument = ReturnDocument.After,
            IsUpsert = false
        };
        var replaced = await _subjectStreams.FindOneAndReplaceAsync(filter, entity, opts);
        return replaced is not null;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var filter = Builders<Domain.Models.SubjectStream.SubjectStream>.Filter.Eq(x => x.Id, id);
        var result = await _subjectStreams.DeleteOneAsync(filter);
        return result.DeletedCount > 0;
    }

    public async Task<bool> PairExistsAsync(string subjectId, string streamId, string? excludeId = null)
    {
        var filter = Builders<Domain.Models.SubjectStream.SubjectStream>.Filter.And(
            Builders<Domain.Models.SubjectStream.SubjectStream>.Filter.Eq(x => x.SubjectId, subjectId),
            Builders<Domain.Models.SubjectStream.SubjectStream>.Filter.Eq(x => x.StreamId, streamId)
        );

        if (!string.IsNullOrWhiteSpace(excludeId))
        {
            filter = Builders<Domain.Models.SubjectStream.SubjectStream>.Filter.And(
                filter,
                Builders<Domain.Models.SubjectStream.SubjectStream>.Filter.Ne(x => x.Id, excludeId)
            );
        }

        var count = await _subjectStreams.CountDocumentsAsync(filter, new CountOptions { Limit = 1 });
        return count > 0;
    }

    public async Task<(int inserted, int failed)> BulkInsertIgnoreDuplicatesAsync(
        List<Domain.Models.SubjectStream.SubjectStream> entities)
    {
        if (entities is null || entities.Count == 0) return (0, 0);

        try
        {
            await _subjectStreams.InsertManyAsync(
                (IEnumerable<Domain.Models.SubjectStream.SubjectStream>)entities,
                new InsertManyOptions { IsOrdered = false } // continue on duplicates
            );
            // If no error, all inserted
            return (entities.Count, 0);
        }
        catch (MongoBulkWriteException<Domain.Models.SubjectStream.SubjectStream> ex)
        {
            // Some failed (likely duplicates due to the unique index)
            var inserted = (int)ex.Result.InsertedCount;
            var failed = ex.WriteErrors?.Count ?? 0;
            return (inserted, failed);
        }
    }
}