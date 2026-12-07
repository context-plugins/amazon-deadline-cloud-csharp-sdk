using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

public record UserJobsFirst
{
    /// <summary>
    /// The user's ID.
    /// </summary>
    [JsonPropertyName("userIdentityId")]
    public required string UserIdentityId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
