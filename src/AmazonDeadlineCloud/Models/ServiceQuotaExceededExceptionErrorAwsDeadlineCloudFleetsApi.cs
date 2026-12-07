using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Extensions;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Models;

public record ServiceQuotaExceededExceptionErrorAwsDeadlineCloudFleetsApi
{
    [JsonPropertyName("message")]
    public required string Message
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A string that describes the reason the quota was exceeded.
    /// </summary>
    [JsonPropertyName("reason")]
    public required ReasonServicequotaexceededexception Reason
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of the affected resource
    /// </summary>
    [JsonPropertyName("resourceType")]
    public required string ResourceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Identifies the service that exceeded the quota.
    /// </summary>
    [JsonPropertyName("serviceCode")]
    public required string ServiceCode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Identifies the quota that has been exceeded.
    /// </summary>
    [JsonPropertyName("quotaCode")]
    public required string QuotaCode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the affected resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceId")]
    public string? ResourceId { get; init; }

    /// <summary>
    /// Information about the resources in use when the exception was thrown.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("context")]
    public IReadOnlyDictionary<string, string>? Context
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ServiceQuotaExceededExceptionErrorAwsDeadlineCloudFleetsApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Message.ValueEquals(other.Message)
            && Reason.ValueEquals(other.Reason)
            && ResourceType.ValueEquals(other.ResourceType)
            && ServiceCode.ValueEquals(other.ServiceCode)
            && QuotaCode.ValueEquals(other.QuotaCode)
            && ResourceId.ValueEquals(other.ResourceId)
            && Context.ValueEquals(other.Context)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Message);
        hash.AddValue(Reason);
        hash.AddValue(ResourceType);
        hash.AddValue(ServiceCode);
        hash.AddValue(QuotaCode);
        hash.AddValue(ResourceId);
        hash.AddValue(Context);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
