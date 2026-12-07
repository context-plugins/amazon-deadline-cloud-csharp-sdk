using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.Search;

/// <summary>
/// The inputs of the SearchJobs operation.
/// </summary>
public sealed record SearchJobsRequest
{
    /// <summary>
    /// The farm ID of the job.
    /// </summary>
    public required string FarmId { get; init; }

    public FarmsSearchJobs20231012Request? Body { get; init; }
}
