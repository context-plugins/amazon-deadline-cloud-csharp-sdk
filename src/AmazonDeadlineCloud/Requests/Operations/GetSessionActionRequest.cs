namespace AmazonDeadlineCloud.Requests.Operations;

/// <summary>
/// The inputs of the GetSessionAction operation.
/// </summary>
public sealed record GetSessionActionRequest
{
    /// <summary>
    /// The farm ID for the session action.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The queue ID for the session action.
    /// </summary>
    public required string QueueId { get; init; }

    /// <summary>
    /// The job ID for the session.
    /// </summary>
    public required string JobId { get; init; }

    /// <summary>
    /// The session action ID for the session.
    /// </summary>
    public required string SessionActionId { get; init; }
}
