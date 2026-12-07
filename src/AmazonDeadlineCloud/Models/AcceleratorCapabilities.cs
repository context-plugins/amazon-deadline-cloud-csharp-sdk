using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Extensions;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

public record AcceleratorCapabilities
{
    /// <summary>
    /// A list of accelerator capabilities requested for this fleet. Only Amazon Elastic Compute Cloud instances that provide these capabilities will be used. For example, if you specify both L4 and T4 chips, Amazon Web Services Deadline Cloud will use Amazon EC2 instances that have either the L4 or the T4 chip installed. You must specify at least one accelerator selection. You cannot specify the same accelerator name multiple times in the selections list. All accelerators in the selections must use the same runtime version.
    /// </summary>
    [JsonPropertyName("selections")]
    public required IReadOnlyList<AcceleratorSelection> Selections
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("count")]
    public AcceleratorCountRange? Count { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AcceleratorCapabilities? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Selections.ValueEquals(other.Selections)
            && Count.ValueEquals(other.Count)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Selections);
        hash.AddValue(Count);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
