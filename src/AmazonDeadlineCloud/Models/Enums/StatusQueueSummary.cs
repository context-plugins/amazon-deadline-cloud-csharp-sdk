using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// That status of the queue.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusQueueSummary>))]
public sealed class StatusQueueSummary : OpenStringEnum<StatusQueueSummary>
{
    private StatusQueueSummary(string value) : base(value)
    {
    }

    public static readonly StatusQueueSummary Idle = new("IDLE");

    public static readonly StatusQueueSummary Scheduling = new("SCHEDULING");

    public static readonly StatusQueueSummary SchedulingBlocked = new("SCHEDULING_BLOCKED");

    public TResult Match<TResult>(Func<TResult> onIdle,
        Func<TResult> onScheduling,
        Func<TResult> onSchedulingBlocked,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Idle => onIdle(),
            _ when this == Scheduling => onScheduling(),
            _ when this == SchedulingBlocked => onSchedulingBlocked(),
            _ => otherwise(Value)
        };

    public void Match(Action onIdle, Action onScheduling, Action onSchedulingBlocked, Action<string> otherwise)
    {
        if (this == Idle) onIdle();
        else if (this == Scheduling) onScheduling();
        else if (this == SchedulingBlocked) onSchedulingBlocked();
        else otherwise(Value);
    }
}
