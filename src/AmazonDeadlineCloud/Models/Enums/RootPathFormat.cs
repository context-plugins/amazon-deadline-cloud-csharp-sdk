using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The format of the root path.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RootPathFormat>))]
public sealed class RootPathFormat : OpenStringEnum<RootPathFormat>
{
    private RootPathFormat(string value) : base(value)
    {
    }

    public static readonly RootPathFormat Windows = new("windows");

    public static readonly RootPathFormat Posix = new("posix");

    public TResult Match<TResult>(Func<TResult> onWindows, Func<TResult> onPosix, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Windows => onWindows(),
            _ when this == Posix => onPosix(),
            _ => otherwise(Value)
        };

    public void Match(Action onWindows, Action onPosix, Action<string> otherwise)
    {
        if (this == Windows) onWindows();
        else if (this == Posix) onPosix();
        else otherwise(Value);
    }
}
