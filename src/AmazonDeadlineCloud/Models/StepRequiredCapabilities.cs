using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Extensions;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

public record StepRequiredCapabilities
{
    /// <summary>
    /// The capability attributes that the step requires.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required IReadOnlyList<StepAttributeCapability> Attributes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The capability amounts that the step requires.
    /// </summary>
    [JsonPropertyName("amounts")]
    public required IReadOnlyList<StepAmountCapability> Amounts
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StepRequiredCapabilities? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Attributes.ValueEquals(other.Attributes)
            && Amounts.ValueEquals(other.Amounts)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Attributes);
        hash.AddValue(Amounts);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
