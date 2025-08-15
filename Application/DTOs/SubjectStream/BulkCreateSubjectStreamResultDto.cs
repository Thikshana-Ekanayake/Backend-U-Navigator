namespace u_navigator_backend.Application.DTOs.SubjectStream;

public class BulkCreateSubjectStreamResultDto
{
    public int Requested { get; set; }
    public int Prepared { get; set; }              // valid, de-duped payload items that we attempted to insert
    public int Inserted { get; set; }              // actually inserted by Mongo
    public int SkippedDuplicates { get; set; }     // duplicates rejected by unique index
    public List<string> NotFoundSubjectMeta { get; set; } = new();
    public List<string> NotFoundStreamMeta  { get; set; } = new();
    public List<string> DuplicatePairsInPayload { get; set; } = new(); // duplicates inside the input list
}