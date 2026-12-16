using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Models;

public record GetVolumeResponse
{
    /// <summary>
    /// The volume ID.
    /// </summary>
    [JsonPropertyName("volumeId")]
    public required string VolumeId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The farm ID of the farm that contains the fleet.
    /// </summary>
    [JsonPropertyName("farmId")]
    public required string FarmId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The fleet ID of the fleet that contains the volume.
    /// </summary>
    [JsonPropertyName("fleetId")]
    public required string FleetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The state of the volume.
    /// </summary>
    [JsonPropertyName("state")]
    public required State State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The volume size in GiB.
    /// </summary>
    [JsonPropertyName("sizeGiB")]
    public required int SizeGiB { get; init; }

    /// <summary>
    /// The Availability Zone ID of the volume.
    /// </summary>
    [JsonPropertyName("availabilityZoneId")]
    public required string AvailabilityZoneId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The worker ID of the worker the volume is attached to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attachedWorkerId")]
    public string? AttachedWorkerId { get; init; }

    /// <summary>
    /// The EBS volume type.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("volumeType")]
    public string VolumeType { get; private init; } = "gp3";

    /// <summary>
    /// The IOPS of the volume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("iops")]
    public int? Iops { get; init; }

    /// <summary>
    /// The throughput of the volume in MiB.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("throughputMiB")]
    public int? ThroughputMiB { get; init; }

    /// <summary>
    /// The date and time the resource was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The date and time the volume was last assigned to a worker.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastAssignedAt")]
    public DateTimeOffset? LastAssignedAt { get; init; }

    /// <summary>
    /// The date and time the volume was last released from a worker.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastReleasedAt")]
    public DateTimeOffset? LastReleasedAt { get; init; }

    /// <summary>
    /// The date and time the volume expires and will be deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expiresAt")]
    public DateTimeOffset? ExpiresAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
