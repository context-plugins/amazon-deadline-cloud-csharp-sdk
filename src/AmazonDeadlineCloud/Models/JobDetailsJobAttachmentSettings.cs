using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

public record JobDetailsJobAttachmentSettings
{
    /// <summary>
    /// The Amazon S3 bucket name.
    /// </summary>
    [JsonPropertyName("s3BucketName")]
    public required string S3BucketName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The root prefix.
    /// </summary>
    [JsonPropertyName("rootPrefix")]
    public required string RootPrefix
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
