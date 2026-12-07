using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

public record WindowsUser
{
    /// <summary>
    /// The user.
    /// </summary>
    [JsonPropertyName("user")]
    public required string User
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The password ARN for the Windows user.
    /// </summary>
    [JsonPropertyName("passwordArn")]
    public required string PasswordArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
