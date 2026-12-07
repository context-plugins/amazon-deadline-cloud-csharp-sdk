using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.Operations;

/// <summary>
/// The inputs of the BatchUpdateJob operation.
/// </summary>
public sealed record BatchUpdateJobRequest
{
    /// <summary>
    /// The unique token which the server uses to recognize retries of the same request.
    /// </summary>
    public string? XAmzClientToken { get; init; }

    public BatchUpdateJob20231012Request? Body { get; init; }
}
