using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The target life cycle status for the session.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TargetLifecycleStatusSessionSummary>))]
public sealed class TargetLifecycleStatusSessionSummary : OpenStringEnum<TargetLifecycleStatusSessionSummary>
{
    private TargetLifecycleStatusSessionSummary(string value) : base(value)
    {
    }

    public static readonly TargetLifecycleStatusSessionSummary Ended = new("ENDED");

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
