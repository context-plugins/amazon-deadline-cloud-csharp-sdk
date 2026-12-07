using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The status of a job in its lifecycle. When you change the status of the job to ARCHIVED, the job can't be scheduled or archived. An archived jobs and its steps and tasks are deleted after 120 days. The job can't be recovered.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LifecycleStatusFarmsQueuesJobsJobId20231012Request>))]
public sealed class LifecycleStatusFarmsQueuesJobsJobId20231012Request : OpenStringEnum<LifecycleStatusFarmsQueuesJobsJobId20231012Request>
{
    private LifecycleStatusFarmsQueuesJobsJobId20231012Request(string value) : base(value)
    {
    }

    public static readonly LifecycleStatusFarmsQueuesJobsJobId20231012Request Archived = new("ARCHIVED");

    public TResult Match<TResult>(Func<TResult> onArchived, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Archived => onArchived(),
            _ => otherwise(Value)
        };

    public void Match(Action onArchived, Action<string> otherwise)
    {
        if (this == Archived) onArchived();
        else otherwise(Value);
    }
}
