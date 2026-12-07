using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Extensions;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

public record BatchGetSessionActionResponse
{
    /// <summary>
    /// A list of session actions that were successfully retrieved.
    /// </summary>
    [JsonPropertyName("sessionActions")]
    public required IReadOnlyList<BatchGetSessionActionItem> SessionActions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of errors for session actions that could not be retrieved.
    /// </summary>
    [JsonPropertyName("errors")]
    public required IReadOnlyList<BatchGetSessionActionError> Errors
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchGetSessionActionResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SessionActions.ValueEquals(other.SessionActions)
            && Errors.ValueEquals(other.Errors)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SessionActions);
        hash.AddValue(Errors);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
