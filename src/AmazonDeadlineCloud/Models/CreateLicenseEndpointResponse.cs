using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

public record CreateLicenseEndpointResponse
{
    /// <summary>
    /// The license endpoint ID.
    /// </summary>
    [JsonPropertyName("licenseEndpointId")]
    public required string LicenseEndpointId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
