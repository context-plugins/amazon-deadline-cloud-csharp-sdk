using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The status of the worker.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusBatchGetWorkerItem>))]
public sealed class StatusBatchGetWorkerItem : OpenStringEnum<StatusBatchGetWorkerItem>
{
    private StatusBatchGetWorkerItem(string value) : base(value)
    {
    }

    public static readonly StatusBatchGetWorkerItem Created = new("CREATED");

    public static readonly StatusBatchGetWorkerItem Started = new("STARTED");

    public static readonly StatusBatchGetWorkerItem Stopping = new("STOPPING");

    public static readonly StatusBatchGetWorkerItem Stopped = new("STOPPED");

    public static readonly StatusBatchGetWorkerItem NotResponding = new("NOT_RESPONDING");

    public static readonly StatusBatchGetWorkerItem NotCompatible = new("NOT_COMPATIBLE");

    public static readonly StatusBatchGetWorkerItem Running = new("RUNNING");

    public static readonly StatusBatchGetWorkerItem Idle = new("IDLE");

    public TResult Match<TResult>(Func<TResult> onCreated,
        Func<TResult> onStarted,
        Func<TResult> onStopping,
        Func<TResult> onStopped,
        Func<TResult> onNotResponding,
        Func<TResult> onNotCompatible,
        Func<TResult> onRunning,
        Func<TResult> onIdle,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Created => onCreated(),
            _ when this == Started => onStarted(),
            _ when this == Stopping => onStopping(),
            _ when this == Stopped => onStopped(),
            _ when this == NotResponding => onNotResponding(),
            _ when this == NotCompatible => onNotCompatible(),
            _ when this == Running => onRunning(),
            _ when this == Idle => onIdle(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreated,
        Action onStarted,
        Action onStopping,
        Action onStopped,
        Action onNotResponding,
        Action onNotCompatible,
        Action onRunning,
        Action onIdle,
        Action<string> otherwise)
    {
        if (this == Created) onCreated();
        else if (this == Started) onStarted();
        else if (this == Stopping) onStopping();
        else if (this == Stopped) onStopped();
        else if (this == NotResponding) onNotResponding();
        else if (this == NotCompatible) onNotCompatible();
        else if (this == Running) onRunning();
        else if (this == Idle) onIdle();
        else otherwise(Value);
    }
}
