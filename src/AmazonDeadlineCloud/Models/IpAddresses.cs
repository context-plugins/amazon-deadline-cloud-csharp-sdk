using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Extensions;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

public record IpAddresses
{
    /// <summary>
    /// The IpV4 address of the network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ipV4Addresses")]
    public IReadOnlyList<string>? IpV4Addresses { get; init; }

    /// <summary>
    /// The IpV6 address for the network and node component.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ipV6Addresses")]
    public IReadOnlyList<string>? IpV6Addresses { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IpAddresses? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IpV4Addresses.ValueEquals(other.IpV4Addresses)
            && IpV6Addresses.ValueEquals(other.IpV6Addresses)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IpV4Addresses);
        hash.AddValue(IpV6Addresses);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
