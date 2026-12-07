using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Models;

public record FarmsQueueFleetAssociationsFleetId20231012Request
{
    /// <summary>
    /// The status to update.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusFarmsQueueFleetAssociationsFleetId20231012Request Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
