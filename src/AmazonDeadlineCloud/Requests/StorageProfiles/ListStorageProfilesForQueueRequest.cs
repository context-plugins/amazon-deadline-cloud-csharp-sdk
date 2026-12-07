namespace AmazonDeadlineCloud.Requests.StorageProfiles;

/// <summary>
/// The inputs of the ListStorageProfilesForQueue operation.
/// </summary>
public sealed record ListStorageProfilesForQueueRequest
{
    /// <summary>
    /// The farm ID of the queue's storage profile.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The queue ID for the storage profile.
    /// </summary>
    public required string QueueId { get; init; }

    /// <summary>
    /// The token for the next set of results, or null to start from the beginning.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return. Use this parameter with NextToken to get results as a set of sequential pages.
    /// </summary>
    public int? MaxResults { get; init; }
}
