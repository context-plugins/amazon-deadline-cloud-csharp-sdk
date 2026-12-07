using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Extensions;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Models;

public record ServiceManagedEc2InstanceCapabilities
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
    /// The operating system (OS) family.
    /// </summary>
    [JsonPropertyName("osFamily")]
    public required OsFamilyServiceManagedEc2InstanceCapabilities OsFamily
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The CPU architecture type.
    /// </summary>
    [JsonPropertyName("cpuArchitectureType")]
    public required CpuArchitectureTypeServiceManagedEc2InstanceCapabilities CpuArchitectureType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rootEbsVolume")]
    public Ec2EbsVolume? RootEbsVolume { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("acceleratorCapabilities")]
    public AcceleratorCapabilities? AcceleratorCapabilities { get; init; }

    /// <summary>
    /// The allowable Amazon EC2 instance types. If you specify allowedInstanceTypes, you can't specify excludedInstanceTypes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedInstanceTypes")]
    public IReadOnlyList<string>? AllowedInstanceTypes { get; init; }

    /// <summary>
    /// The instance types to exclude from the fleet. If you specify excludedInstanceTypes, you can't specify allowedInstanceTypes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("excludedInstanceTypes")]
    public IReadOnlyList<string>? ExcludedInstanceTypes { get; init; }

    /// <summary>
    /// The custom capability amounts to require for instances in this fleet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customAmounts")]
    public IReadOnlyList<FleetAmountCapability>? CustomAmounts { get; init; }

    /// <summary>
    /// The custom capability attributes to require for instances in this fleet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customAttributes")]
    public IReadOnlyList<FleetAttributeCapability>? CustomAttributes { get; init; }

    /// <summary>
    /// The software add-ons that the service installs on worker hosts when they launch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("softwareAddOns")]
    public IReadOnlyList<FleetSoftwareAddOn>? SoftwareAddOns { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ServiceManagedEc2InstanceCapabilities? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VCpuCount.ValueEquals(other.VCpuCount)
            && MemoryMiB.ValueEquals(other.MemoryMiB)
            && OsFamily.ValueEquals(other.OsFamily)
            && CpuArchitectureType.ValueEquals(other.CpuArchitectureType)
            && RootEbsVolume.ValueEquals(other.RootEbsVolume)
            && AcceleratorCapabilities.ValueEquals(other.AcceleratorCapabilities)
            && AllowedInstanceTypes.ValueEquals(other.AllowedInstanceTypes)
            && ExcludedInstanceTypes.ValueEquals(other.ExcludedInstanceTypes)
            && CustomAmounts.ValueEquals(other.CustomAmounts)
            && CustomAttributes.ValueEquals(other.CustomAttributes)
            && SoftwareAddOns.ValueEquals(other.SoftwareAddOns)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(VCpuCount);
        hash.AddValue(MemoryMiB);
        hash.AddValue(OsFamily);
        hash.AddValue(CpuArchitectureType);
        hash.AddValue(RootEbsVolume);
        hash.AddValue(AcceleratorCapabilities);
        hash.AddValue(AllowedInstanceTypes);
        hash.AddValue(ExcludedInstanceTypes);
        hash.AddValue(CustomAmounts);
        hash.AddValue(CustomAttributes);
        hash.AddValue(SoftwareAddOns);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
