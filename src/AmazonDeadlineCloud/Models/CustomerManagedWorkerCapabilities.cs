using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Extensions;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Models;

public record CustomerManagedWorkerCapabilities
{
    [JsonPropertyName("vCpuCount")]
    public required VCpuCountRange VCpuCount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("memoryMiB")]
    public required MemoryMiBRange MemoryMiB
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The accelerator types for the customer managed worker capabilities.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("acceleratorTypes")]
    public IReadOnlyList<AcceleratorType>? AcceleratorTypes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("acceleratorCount")]
    public AcceleratorCountRange? AcceleratorCount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("acceleratorTotalMemoryMiB")]
    public AcceleratorTotalMemoryMiBRange? AcceleratorTotalMemoryMiB { get; init; }

    /// <summary>
    /// The operating system (OS) family.
    /// </summary>
    [JsonPropertyName("osFamily")]
    public required OsFamily OsFamily
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The CPU architecture type for the customer managed worker capabilities.
    /// </summary>
    [JsonPropertyName("cpuArchitectureType")]
    public required CpuArchitectureType CpuArchitectureType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Custom requirement ranges for customer managed worker capabilities.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customAmounts")]
    public IReadOnlyList<FleetAmountCapability>? CustomAmounts { get; init; }

    /// <summary>
    /// Custom attributes for the customer manged worker capabilities.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customAttributes")]
    public IReadOnlyList<FleetAttributeCapability>? CustomAttributes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CustomerManagedWorkerCapabilities? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VCpuCount.ValueEquals(other.VCpuCount)
            && MemoryMiB.ValueEquals(other.MemoryMiB)
            && AcceleratorTypes.ValueEquals(other.AcceleratorTypes)
            && AcceleratorCount.ValueEquals(other.AcceleratorCount)
            && AcceleratorTotalMemoryMiB.ValueEquals(other.AcceleratorTotalMemoryMiB)
            && OsFamily.ValueEquals(other.OsFamily)
            && CpuArchitectureType.ValueEquals(other.CpuArchitectureType)
            && CustomAmounts.ValueEquals(other.CustomAmounts)
            && CustomAttributes.ValueEquals(other.CustomAttributes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(VCpuCount);
        hash.AddValue(MemoryMiB);
        hash.AddValue(AcceleratorTypes);
        hash.AddValue(AcceleratorCount);
        hash.AddValue(AcceleratorTotalMemoryMiB);
        hash.AddValue(OsFamily);
        hash.AddValue(CpuArchitectureType);
        hash.AddValue(CustomAmounts);
        hash.AddValue(CustomAttributes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
