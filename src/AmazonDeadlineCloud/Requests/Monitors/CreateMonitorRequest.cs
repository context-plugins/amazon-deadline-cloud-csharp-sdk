using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.Monitors;

/// <summary>
/// The inputs of the CreateMonitor operation.
/// </summary>
public sealed record CreateMonitorRequest
{
    /// <summary>
    /// The unique token which the server uses to recognize retries of the same request.
    /// </summary>
    public string? XAmzClientToken { get; init; }

    public Monitors20231012Request? Body { get; init; }
}
