namespace AmazonDeadlineCloud.Requests.Monitors;

/// <summary>
/// The inputs of the GetMonitor operation.
/// </summary>
public sealed record GetMonitorRequest
{
    /// <summary>
    /// The unique identifier for the monitor. This ID is returned by the CreateMonitor operation.
    /// </summary>
    public required string MonitorId { get; init; }
}
