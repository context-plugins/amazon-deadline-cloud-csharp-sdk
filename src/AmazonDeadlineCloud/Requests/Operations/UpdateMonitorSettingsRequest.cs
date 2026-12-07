using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.Operations;

/// <summary>
/// The inputs of the UpdateMonitorSettings operation.
/// </summary>
public sealed record UpdateMonitorSettingsRequest
{
    /// <summary>
    /// The unique identifier of the monitor to update settings for.
    /// </summary>
    public required string MonitorId { get; init; }

    public MonitorsSettings20231012Request? Body { get; init; }
}
