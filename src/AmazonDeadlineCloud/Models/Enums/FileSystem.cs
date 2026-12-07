using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The file system location for the attachments.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FileSystem>))]
public sealed class FileSystem : OpenStringEnum<FileSystem>
{
    private FileSystem(string value) : base(value)
    {
    }

    public static readonly FileSystem Copied = new("COPIED");

    public static readonly FileSystem Virtual = new("VIRTUAL");

    public TResult Match<TResult>(Func<TResult> onCopied, Func<TResult> onVirtual, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Copied => onCopied(),
            _ when this == Virtual => onVirtual(),
            _ => otherwise(Value)
        };

    public void Match(Action onCopied, Action onVirtual, Action<string> otherwise)
    {
        if (this == Copied) onCopied();
        else if (this == Virtual) onVirtual();
        else otherwise(Value);
    }
}
