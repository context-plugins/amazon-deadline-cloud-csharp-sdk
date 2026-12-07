using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The initial job status when it is created. Jobs that are created with a SUSPENDED status will not run until manually requeued.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TargetTaskRunStatusFarmsQueuesJobs20231012Request>))]
public sealed class TargetTaskRunStatusFarmsQueuesJobs20231012Request : OpenStringEnum<TargetTaskRunStatusFarmsQueuesJobs20231012Request>
{
    private TargetTaskRunStatusFarmsQueuesJobs20231012Request(string value) : base(value)
    {
    }

    public static readonly TargetTaskRunStatusFarmsQueuesJobs20231012Request Ready = new("READY");

    public static readonly TargetTaskRunStatusFarmsQueuesJobs20231012Request Suspended = new("SUSPENDED");

    public TResult Match<TResult>(Func<TResult> onReady, Func<TResult> onSuspended, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ready => onReady(),
            _ when this == Suspended => onSuspended(),
            _ => otherwise(Value)
        };

    public void Match(Action onReady, Action onSuspended, Action<string> otherwise)
    {
        if (this == Ready) onReady();
        else if (this == Suspended) onSuspended();
        else otherwise(Value);
    }
}
