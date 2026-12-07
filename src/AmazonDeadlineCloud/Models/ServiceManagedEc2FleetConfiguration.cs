using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

public record ServiceManagedEc2FleetConfiguration
{
    [JsonPropertyName("instanceCapabilities")]
    public required ServiceManagedEc2InstanceCapabilities InstanceCapabilities
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("instanceMarketOptions")]
    public required ServiceManagedEc2InstanceMarketOptions InstanceMarketOptions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vpcConfiguration")]
    public VpcConfiguration? VpcConfiguration { get; init; }

    /// <summary>
    /// The storage profile ID for the service managed EC2 fleet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storageProfileId")]
    public string? StorageProfileId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("persistentVolumeConfiguration")]
    public PersistentVolumeConfiguration? PersistentVolumeConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoScalingConfiguration")]
    public ServiceManagedEc2AutoScalingConfiguration? AutoScalingConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
