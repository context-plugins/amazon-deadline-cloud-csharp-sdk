using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The step consumer status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusStepConsumer>))]
public sealed class StatusStepConsumer : OpenStringEnum<StatusStepConsumer>
{
    private StatusStepConsumer(string value) : base(value)
    {
    }

    public static readonly StatusStepConsumer Resolved = new("RESOLVED");

    public static readonly StatusStepConsumer Unresolved = new("UNRESOLVED");

    public TResult Match<TResult>(Func<TResult> onResolved,
        Func<TResult> onUnresolved,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Resolved => onResolved(),
            _ when this == Unresolved => onUnresolved(),
            _ => otherwise(Value)
        };

    public void Match(Action onResolved, Action onUnresolved, Action<string> otherwise)
    {
        if (this == Resolved) onResolved();
        else if (this == Unresolved) onUnresolved();
        else otherwise(Value);
    }
}
