using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.Monitors;

/// <summary>
/// The inputs of the UpdateMonitor operation.
/// </summary>
public sealed record UpdateMonitorRequest
{
    /// <summary>
    /// The unique identifier of the monitor to update.
    /// </summary>
    public required string MonitorId { get; init; }

    public Monitors20231012RequestUpdateMonitor? Body { get; init; }
}
