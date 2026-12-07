namespace AmazonDeadlineCloud.Requests.StorageProfiles;

/// <summary>
/// The inputs of the GetStorageProfileForQueue operation.
/// </summary>
public sealed record GetStorageProfileForQueueRequest
{
    /// <summary>
    /// The farm ID for the queue in storage profile.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The queue ID the queue in the storage profile.
    /// </summary>
    public required string QueueId { get; init; }

    /// <summary>
    /// The storage profile ID for the storage profile in the queue.
    /// </summary>
    public required string StorageProfileId { get; init; }
}
