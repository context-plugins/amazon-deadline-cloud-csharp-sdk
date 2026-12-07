using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The type of operating system (OS) for the storage profile.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OsFamilyFarmsStorageProfiles20231012Request>))]
public sealed class OsFamilyFarmsStorageProfiles20231012Request : OpenStringEnum<OsFamilyFarmsStorageProfiles20231012Request>
{
    private OsFamilyFarmsStorageProfiles20231012Request(string value) : base(value)
    {
    }

    public static readonly OsFamilyFarmsStorageProfiles20231012Request Windows = new("WINDOWS");

    public static readonly OsFamilyFarmsStorageProfiles20231012Request Linux = new("LINUX");

    public static readonly OsFamilyFarmsStorageProfiles20231012Request Macos = new("MACOS");

    public TResult Match<TResult>(Func<TResult> onWindows,
        Func<TResult> onLinux,
        Func<TResult> onMacos,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Windows => onWindows(),
            _ when this == Linux => onLinux(),
            _ when this == Macos => onMacos(),
            _ => otherwise(Value)
        };

    public void Match(Action onWindows, Action onLinux, Action onMacos, Action<string> otherwise)
    {
        if (this == Windows) onWindows();
        else if (this == Linux) onLinux();
        else if (this == Macos) onMacos();
        else otherwise(Value);
    }
}
