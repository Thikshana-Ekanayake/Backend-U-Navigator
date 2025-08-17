namespace u_navigator_backend.Application.DTOs.District;

public class BulkCreateDistrictResultDto
{
    public int Requested { get; set; }                // how many items received
    public int Prepared { get; set; }                 // how many valid after trimming + de-duping in payload
    public int Inserted { get; set; }                 // how many inserted into Mongo
    public int SkippedDuplicates { get; set; }        // how many failed due to duplicate keys (existing MetaCode)
    public List<string> NotValid { get; set; } = new();           // items rejected (missing name/metacode)
    public List<string> DuplicatesInPayload { get; set; } = new();
}