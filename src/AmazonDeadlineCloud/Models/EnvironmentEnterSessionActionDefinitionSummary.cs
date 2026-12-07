using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

public record EnvironmentEnterSessionActionDefinitionSummary
{
    /// <summary>
    /// The environment ID.
    /// </summary>
    [JsonPropertyName("environmentId")]
    public required string EnvironmentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
