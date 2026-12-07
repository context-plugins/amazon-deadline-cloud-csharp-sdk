using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Extensions;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

public record ThrottlingExceptionError
{
    [JsonPropertyName("message")]
    public required string Message
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Identifies the service that is being throttled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceCode")]
    public string? ServiceCode { get; init; }

    /// <summary>
    /// Identifies the quota that is being throttled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("quotaCode")]
    public string? QuotaCode { get; init; }

    /// <summary>
    /// The number of seconds a client should wait before retrying the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("retryAfterSeconds")]
    public int? RetryAfterSeconds { get; init; }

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

    public virtual bool Equals(ThrottlingExceptionError? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Message.ValueEquals(other.Message)
            && ServiceCode.ValueEquals(other.ServiceCode)
            && QuotaCode.ValueEquals(other.QuotaCode)
            && RetryAfterSeconds.ValueEquals(other.RetryAfterSeconds)
            && Context.ValueEquals(other.Context)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Message);
        hash.AddValue(ServiceCode);
        hash.AddValue(QuotaCode);
        hash.AddValue(RetryAfterSeconds);
        hash.AddValue(Context);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
