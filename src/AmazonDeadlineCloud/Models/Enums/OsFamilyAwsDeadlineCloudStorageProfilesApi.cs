using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The operating system of the storage profile in the queue.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OsFamilyAwsDeadlineCloudStorageProfilesApi>))]
public sealed class OsFamilyAwsDeadlineCloudStorageProfilesApi : OpenStringEnum<OsFamilyAwsDeadlineCloudStorageProfilesApi>
{
    private OsFamilyAwsDeadlineCloudStorageProfilesApi(string value) : base(value)
    {
    }

    public static readonly OsFamilyAwsDeadlineCloudStorageProfilesApi Windows = new("WINDOWS");

    public static readonly OsFamilyAwsDeadlineCloudStorageProfilesApi Linux = new("LINUX");

    public static readonly OsFamilyAwsDeadlineCloudStorageProfilesApi Macos = new("MACOS");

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
