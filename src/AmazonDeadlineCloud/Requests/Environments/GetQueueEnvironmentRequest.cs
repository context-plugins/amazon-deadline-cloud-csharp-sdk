namespace AmazonDeadlineCloud.Requests.Environments;

/// <summary>
/// The inputs of the GetQueueEnvironment operation.
/// </summary>
public sealed record GetQueueEnvironmentRequest
{
    /// <summary>
    /// The farm ID for the queue environment.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The queue ID for the queue environment.
    /// </summary>
    public required string QueueId { get; init; }

    /// <summary>
    /// The queue environment ID.
    /// </summary>
    public required string QueueEnvironmentId { get; init; }
}
