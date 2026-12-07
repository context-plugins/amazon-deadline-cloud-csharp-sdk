using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

public record CreateFleetResponse
{
    /// <summary>
    /// The fleet ID.
    /// </summary>
    [JsonPropertyName("fleetId")]
    public required string FleetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
