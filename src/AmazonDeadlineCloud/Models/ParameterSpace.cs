using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Extensions;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

public record ParameterSpace
{
    /// <summary>
    /// The parameters to search for.
    /// </summary>
    [JsonPropertyName("parameters")]
    public required IReadOnlyList<StepParameter> Parameters
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The combination expression to use in the search.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("combination")]
    public string? Combination { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ParameterSpace? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Parameters.ValueEquals(other.Parameters)
            && Combination.ValueEquals(other.Combination)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Parameters);
        hash.AddValue(Combination);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
