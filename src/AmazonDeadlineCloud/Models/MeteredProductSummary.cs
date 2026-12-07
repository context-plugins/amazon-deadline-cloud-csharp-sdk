using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

public record MeteredProductSummary
{
    /// <summary>
    /// The product ID.
    /// </summary>
    [JsonPropertyName("productId")]
    public required string ProductId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The family to which the metered product belongs.
    /// </summary>
    [JsonPropertyName("family")]
    public required string Family
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The vendor.
    /// </summary>
    [JsonPropertyName("vendor")]
    public required string Vendor
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The port on which the metered product should run.
    /// </summary>
    [JsonPropertyName("port")]
    public required int Port { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
