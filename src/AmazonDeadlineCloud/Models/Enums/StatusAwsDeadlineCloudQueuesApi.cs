using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The status of the queue. ACTIVE–The queue is active. SCHEDULING–The queue is scheduling. SCHEDULING_BLOCKED–The queue scheduling is blocked. See the provided reason.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsDeadlineCloudQueuesApi>))]
public sealed class StatusAwsDeadlineCloudQueuesApi : OpenStringEnum<StatusAwsDeadlineCloudQueuesApi>
{
    private StatusAwsDeadlineCloudQueuesApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsDeadlineCloudQueuesApi Idle = new("IDLE");

    public static readonly StatusAwsDeadlineCloudQueuesApi Scheduling = new("SCHEDULING");

    public static readonly StatusAwsDeadlineCloudQueuesApi SchedulingBlocked = new("SCHEDULING_BLOCKED");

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
