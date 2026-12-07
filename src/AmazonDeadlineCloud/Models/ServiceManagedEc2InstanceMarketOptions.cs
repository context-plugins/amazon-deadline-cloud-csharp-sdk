using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Models;

public record ServiceManagedEc2InstanceMarketOptions
{
    /// <summary>
    /// The Amazon EC2 instance type.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeAwsDeadlineCloudFleetsApi Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
