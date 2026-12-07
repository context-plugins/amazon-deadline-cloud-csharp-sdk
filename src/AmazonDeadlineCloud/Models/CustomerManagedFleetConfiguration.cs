using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Models;

public record CustomerManagedFleetConfiguration
{
    /// <summary>
    /// The Auto Scaling mode for the customer managed fleet.
    /// </summary>
    [JsonPropertyName("mode")]
    public required Mode Mode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoScalingConfiguration")]
    public CustomerManagedAutoScalingConfiguration? AutoScalingConfiguration { get; init; }

    [JsonPropertyName("workerCapabilities")]
    public required CustomerManagedWorkerCapabilities WorkerCapabilities
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The storage profile ID for the customer managed fleet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storageProfileId")]
    public string? StorageProfileId { get; init; }

    /// <summary>
    /// The tag propagation mode for the customer managed fleet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tagPropagationMode")]
    public TagPropagationMode? TagPropagationMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
