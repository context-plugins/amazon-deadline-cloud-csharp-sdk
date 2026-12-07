using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.Environments;

/// <summary>
/// The inputs of the CreateQueueEnvironment operation.
/// </summary>
public sealed record CreateQueueEnvironmentRequest
{
    /// <summary>
    /// The farm ID of the farm to connect to the environment.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The queue ID to connect the queue and environment.
    /// </summary>
    public required string QueueId { get; init; }

    /// <summary>
    /// The unique token which the server uses to recognize retries of the same request.
    /// </summary>
    public string? XAmzClientToken { get; init; }

    public FarmsQueuesEnvironments20231012Request? Body { get; init; }
}
