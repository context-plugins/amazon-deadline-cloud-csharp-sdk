using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Extensions;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

public record BatchGetWorker20231012Request
{
    /// <summary>
    /// The list of worker identifiers to retrieve. You can specify up to 100 identifiers per request.
    /// </summary>
    [JsonPropertyName("identifiers")]
    public required IReadOnlyList<BatchGetWorkerIdentifier> Identifiers
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchGetWorker20231012Request? other)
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
