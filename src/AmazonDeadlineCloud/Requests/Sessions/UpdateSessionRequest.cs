using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.Sessions;

/// <summary>
/// The inputs of the UpdateSession operation.
/// </summary>
public sealed record UpdateSessionRequest
{
    /// <summary>
    /// The farm ID to update in the session.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The queue ID to update in the session.
    /// </summary>
    public required string QueueId { get; init; }

    /// <summary>
    /// The job ID to update in the session.
    /// </summary>
    public required string JobId { get; init; }

    /// <summary>
    /// The session ID to update.
    /// </summary>
    public required string SessionId { get; init; }

    /// <summary>
    /// The unique token which the server uses to recognize retries of the same request.
    /// </summary>
    public string? XAmzClientToken { get; init; }

    public FarmsQueuesJobsJobIdSessionsSessionId20231012Request? Body { get; init; }
}
