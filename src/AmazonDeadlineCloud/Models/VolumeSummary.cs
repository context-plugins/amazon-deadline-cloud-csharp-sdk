using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Models;

public record VolumeSummary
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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
