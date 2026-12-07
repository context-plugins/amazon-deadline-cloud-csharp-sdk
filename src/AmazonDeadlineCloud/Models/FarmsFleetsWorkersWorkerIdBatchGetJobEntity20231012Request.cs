using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Extensions;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

public record FarmsFleetsWorkersWorkerIdBatchGetJobEntity20231012Request
{
    /// <summary>
    /// The job identifiers to include within the job entity batch details.
    /// </summary>
    [JsonPropertyName("identifiers")]
    public required IReadOnlyList<JobEntityIdentifiersUnion> Identifiers
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FarmsFleetsWorkersWorkerIdBatchGetJobEntity20231012Request? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Identifiers.ValueEquals(other.Identifiers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Identifiers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
