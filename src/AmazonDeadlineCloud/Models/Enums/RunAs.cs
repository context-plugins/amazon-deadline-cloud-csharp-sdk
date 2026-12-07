using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// Specifies whether the job should run using the queue's system user or if the job should run using the worker agent system user.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RunAs>))]
public sealed class RunAs : OpenStringEnum<RunAs>
{
    private RunAs(string value) : base(value)
    {
    }

    public static readonly RunAs QueueConfiguredUser = new("QUEUE_CONFIGURED_USER");

    public static readonly RunAs WorkerAgentUser = new("WORKER_AGENT_USER");

    public TResult Match<TResult>(Func<TResult> onQueueConfiguredUser,
        Func<TResult> onWorkerAgentUser,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == QueueConfiguredUser => onQueueConfiguredUser(),
            _ when this == WorkerAgentUser => onWorkerAgentUser(),
            _ => otherwise(Value)
        };

    public void Match(Action onQueueConfiguredUser, Action onWorkerAgentUser, Action<string> otherwise)
    {
        if (this == QueueConfiguredUser) onQueueConfiguredUser();
        else if (this == WorkerAgentUser) onWorkerAgentUser();
        else otherwise(Value);
    }
}
