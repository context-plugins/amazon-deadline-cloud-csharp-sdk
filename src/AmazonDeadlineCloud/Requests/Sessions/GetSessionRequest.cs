namespace AmazonDeadlineCloud.Requests.Sessions;

/// <summary>
/// The inputs of the GetSession operation.
/// </summary>
public sealed record GetSessionRequest
{
    /// <summary>
    /// The farm ID for the session.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The queue ID for the session.
    /// </summary>
    public required string QueueId { get; init; }

    /// <summary>
    /// The job ID for the session.
    /// </summary>
    public required string JobId { get; init; }

    /// <summary>
    /// The session ID.
    /// </summary>
    public required string SessionId { get; init; }
}
