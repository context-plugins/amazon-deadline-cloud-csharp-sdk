using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Extensions;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

public record BatchUpdateJob20231012Request
{
    /// <summary>
    /// The list of jobs to update. You can specify up to 100 jobs per request.
    /// </summary>
    [JsonPropertyName("jobs")]
    public required IReadOnlyList<BatchUpdateJobItem> Jobs
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchUpdateJob20231012Request? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Jobs.ValueEquals(other.Jobs)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Jobs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
