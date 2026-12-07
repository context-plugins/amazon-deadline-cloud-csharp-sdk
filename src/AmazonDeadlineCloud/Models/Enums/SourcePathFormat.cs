using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The source path format.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourcePathFormat>))]
public sealed class SourcePathFormat : OpenStringEnum<SourcePathFormat>
{
    private SourcePathFormat(string value) : base(value)
    {
    }

    public static readonly SourcePathFormat Windows = new("windows");

    public static readonly SourcePathFormat Posix = new("posix");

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
