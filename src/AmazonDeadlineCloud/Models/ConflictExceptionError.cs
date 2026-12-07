using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Extensions;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Models;

public record ConflictExceptionError
{
    [JsonPropertyName("message")]
    public required string Message
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description of the error.
    /// </summary>
    [JsonPropertyName("reason")]
    public required ReasonAwsDeadlineCloudFleetsApi Reason
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the resource in use.
    /// </summary>
    [JsonPropertyName("resourceId")]
    public required string ResourceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of the resource in use.
    /// </summary>
    [JsonPropertyName("resourceType")]
    public required string ResourceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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

    public virtual bool Equals(ConflictExceptionError? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Message.ValueEquals(other.Message)
            && Reason.ValueEquals(other.Reason)
            && ResourceId.ValueEquals(other.ResourceId)
            && ResourceType.ValueEquals(other.ResourceType)
            && Context.ValueEquals(other.Context)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Message);
        hash.AddValue(Reason);
        hash.AddValue(ResourceId);
        hash.AddValue(ResourceType);
        hash.AddValue(Context);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
