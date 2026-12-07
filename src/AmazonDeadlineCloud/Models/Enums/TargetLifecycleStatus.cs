using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The target life cycle status for the session.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TargetLifecycleStatus>))]
public sealed class TargetLifecycleStatus : OpenStringEnum<TargetLifecycleStatus>
{
    private TargetLifecycleStatus(string value) : base(value)
    {
    }

    public static readonly TargetLifecycleStatus Ended = new("ENDED");

    public TResult Match<TResult>(Func<TResult> onEnded, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ended => onEnded(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnded, Action<string> otherwise)
    {
        if (this == Ended) onEnded();
        else otherwise(Value);
    }
}
