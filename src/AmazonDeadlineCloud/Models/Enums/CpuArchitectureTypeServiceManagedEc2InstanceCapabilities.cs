using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The CPU architecture type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CpuArchitectureTypeServiceManagedEc2InstanceCapabilities>))]
public sealed class CpuArchitectureTypeServiceManagedEc2InstanceCapabilities : OpenStringEnum<CpuArchitectureTypeServiceManagedEc2InstanceCapabilities>
{
    private CpuArchitectureTypeServiceManagedEc2InstanceCapabilities(string value) : base(value)
    {
    }

    public static readonly CpuArchitectureTypeServiceManagedEc2InstanceCapabilities X8664 = new("x86_64");

    public static readonly CpuArchitectureTypeServiceManagedEc2InstanceCapabilities Arm64 = new("arm64");

    public TResult Match<TResult>(Func<TResult> onX8664, Func<TResult> onArm64, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == X8664 => onX8664(),
            _ when this == Arm64 => onArm64(),
            _ => otherwise(Value)
        };

    public void Match(Action onX8664, Action onArm64, Action<string> otherwise)
    {
        if (this == X8664) onX8664();
        else if (this == Arm64) onArm64();
        else otherwise(Value);
    }
}
