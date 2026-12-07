using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The type of usage for the statistics.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UsageType>))]
public sealed class UsageType : OpenStringEnum<UsageType>
{
    private UsageType(string value) : base(value)
    {
    }

    public static readonly UsageType Compute = new("COMPUTE");

    public static readonly UsageType License = new("LICENSE");

    public static readonly UsageType PersistentVolume = new("PERSISTENT_VOLUME");

    public TResult Match<TResult>(Func<TResult> onCompute,
        Func<TResult> onLicense,
        Func<TResult> onPersistentVolume,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Compute => onCompute(),
            _ when this == License => onLicense(),
            _ when this == PersistentVolume => onPersistentVolume(),
            _ => otherwise(Value)
        };

    public void Match(Action onCompute, Action onLicense, Action onPersistentVolume, Action<string> otherwise)
    {
        if (this == Compute) onCompute();
        else if (this == License) onLicense();
        else if (this == PersistentVolume) onPersistentVolume();
        else otherwise(Value);
    }
}
