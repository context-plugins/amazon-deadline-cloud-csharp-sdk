using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

public record CreateWorkerResponse
{
    /// <summary>
    /// The worker ID.
    /// </summary>
    [JsonPropertyName("workerId")]
    public required string WorkerId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
