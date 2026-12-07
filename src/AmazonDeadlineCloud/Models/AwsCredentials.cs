using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

public record AwsCredentials
{
    /// <summary>
    /// The IAM access key ID.
    /// </summary>
    [JsonPropertyName("accessKeyId")]
    public required string AccessKeyId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The IAM secret access key.
    /// </summary>
    [JsonPropertyName("secretAccessKey")]
    public required string SecretAccessKey
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The IAM session token
    /// </summary>
    [JsonPropertyName("sessionToken")]
    public required string SessionToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The expiration date and time of the IAM credentials.
    /// </summary>
    [JsonPropertyName("expiration")]
    public required DateTimeOffset Expiration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
