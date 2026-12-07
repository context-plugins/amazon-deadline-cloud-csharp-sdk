namespace AmazonDeadlineCloud.Requests.Operations;

/// <summary>
/// The inputs of the GetMonitorSettings operation.
/// </summary>
public sealed record GetMonitorSettingsRequest
{
    /// <summary>
    /// The unique identifier of the monitor. This ID is returned by the CreateMonitor operation, and is included in the response to the ListMonitors operation.
    /// </summary>
    public required string MonitorId { get; init; }
}
