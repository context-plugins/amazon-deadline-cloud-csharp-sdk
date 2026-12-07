using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

public record CreateMonitorResponse
{
    /// <summary>
    /// The unique identifier of the monitor.
    /// </summary>
    [JsonPropertyName("monitorId")]
    public required string MonitorId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name that IAM Identity Center assigns to the monitor.
    /// </summary>
    [JsonPropertyName("identityCenterApplicationArn")]
    public required string IdentityCenterApplicationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
