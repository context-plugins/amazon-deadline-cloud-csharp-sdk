using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

public record CreateStorageProfileResponse
{
    /// <summary>
    /// The storage profile ID.
    /// </summary>
    [JsonPropertyName("storageProfileId")]
    public required string StorageProfileId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
