using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The operating system (OS) family.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OsFamilyServiceManagedEc2InstanceCapabilities>))]
public sealed class OsFamilyServiceManagedEc2InstanceCapabilities : OpenStringEnum<OsFamilyServiceManagedEc2InstanceCapabilities>
{
    private OsFamilyServiceManagedEc2InstanceCapabilities(string value) : base(value)
    {
    }

    public static readonly OsFamilyServiceManagedEc2InstanceCapabilities Windows = new("WINDOWS");

    public static readonly OsFamilyServiceManagedEc2InstanceCapabilities Linux = new("LINUX");

    public TResult Match<TResult>(Func<TResult> onWindows, Func<TResult> onLinux, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Windows => onWindows(),
            _ when this == Linux => onLinux(),
            _ => otherwise(Value)
        };

    public void Match(Action onWindows, Action onLinux, Action<string> otherwise)
    {
        if (this == Windows) onWindows();
        else if (this == Linux) onLinux();
        else otherwise(Value);
    }
}
