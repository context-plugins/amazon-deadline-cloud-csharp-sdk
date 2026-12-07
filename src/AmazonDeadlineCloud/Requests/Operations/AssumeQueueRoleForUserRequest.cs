namespace AmazonDeadlineCloud.Requests.Operations;

/// <summary>
/// The inputs of the AssumeQueueRoleForUser operation.
/// </summary>
public sealed record AssumeQueueRoleForUserRequest
{
    /// <summary>
    /// The farm ID of the queue that the user assumes the role for.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The queue ID of the queue that the user assumes the role for.
    /// </summary>
    public required string QueueId { get; init; }
}
