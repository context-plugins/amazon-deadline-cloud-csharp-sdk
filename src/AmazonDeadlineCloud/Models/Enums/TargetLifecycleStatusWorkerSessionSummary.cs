using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The life cycle status
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TargetLifecycleStatusWorkerSessionSummary>))]
public sealed class TargetLifecycleStatusWorkerSessionSummary : OpenStringEnum<TargetLifecycleStatusWorkerSessionSummary>
{
    private TargetLifecycleStatusWorkerSessionSummary(string value) : base(value)
    {
    }

    public static readonly TargetLifecycleStatusWorkerSessionSummary Ended = new("ENDED");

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
