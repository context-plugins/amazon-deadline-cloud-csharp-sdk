using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.Operations;

/// <summary>
/// The inputs of the BatchUpdateTask operation.
/// </summary>
public sealed record BatchUpdateTaskRequest
{
    /// <summary>
    /// The unique token which the server uses to recognize retries of the same request.
    /// </summary>
    public string? XAmzClientToken { get; init; }

    public BatchUpdateTask20231012Request? Body { get; init; }
}
