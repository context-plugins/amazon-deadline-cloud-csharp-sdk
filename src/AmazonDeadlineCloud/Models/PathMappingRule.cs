using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Models;

public record PathMappingRule
{
    /// <summary>
    /// The source path format.
    /// </summary>
    [JsonPropertyName("sourcePathFormat")]
    public required SourcePathFormat SourcePathFormat
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The source path.
    /// </summary>
    [JsonPropertyName("sourcePath")]
    public required string SourcePath
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The destination path.
    /// </summary>
    [JsonPropertyName("destinationPath")]
    public required string DestinationPath
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
