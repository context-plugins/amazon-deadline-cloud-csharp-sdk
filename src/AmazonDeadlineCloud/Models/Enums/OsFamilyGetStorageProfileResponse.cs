using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The operating system (OS) for the storage profile.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OsFamilyGetStorageProfileResponse>))]
public sealed class OsFamilyGetStorageProfileResponse : OpenStringEnum<OsFamilyGetStorageProfileResponse>
{
    private OsFamilyGetStorageProfileResponse(string value) : base(value)
    {
    }

    public static readonly OsFamilyGetStorageProfileResponse Windows = new("WINDOWS");

    public static readonly OsFamilyGetStorageProfileResponse Linux = new("LINUX");

    public static readonly OsFamilyGetStorageProfileResponse Macos = new("MACOS");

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
