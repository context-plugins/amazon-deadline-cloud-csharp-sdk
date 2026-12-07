using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.Environments;

/// <summary>
/// The inputs of the UpdateQueueEnvironment operation.
/// </summary>
public sealed record UpdateQueueEnvironmentRequest
{
    /// <summary>
    /// The farm ID of the queue environment to update.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The queue ID of the queue environment to update.
    /// </summary>
    public required string QueueId { get; init; }

    /// <summary>
    /// The queue environment ID to update.
    /// </summary>
    public required string QueueEnvironmentId { get; init; }

    /// <summary>
    /// The unique token which the server uses to recognize retries of the same request.
    /// </summary>
    public string? XAmzClientToken { get; init; }

    public FarmsQueuesEnvironmentsQueueEnvironmentId20231012Request? Body { get; init; }
}
