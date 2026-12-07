using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The status of the worker search.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsDeadlineCloudSearchApi>))]
public sealed class StatusAwsDeadlineCloudSearchApi : OpenStringEnum<StatusAwsDeadlineCloudSearchApi>
{
    private StatusAwsDeadlineCloudSearchApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsDeadlineCloudSearchApi Created = new("CREATED");

    public static readonly StatusAwsDeadlineCloudSearchApi Started = new("STARTED");

    public static readonly StatusAwsDeadlineCloudSearchApi Stopping = new("STOPPING");

    public static readonly StatusAwsDeadlineCloudSearchApi Stopped = new("STOPPED");

    public static readonly StatusAwsDeadlineCloudSearchApi NotResponding = new("NOT_RESPONDING");

    public static readonly StatusAwsDeadlineCloudSearchApi NotCompatible = new("NOT_COMPATIBLE");

    public static readonly StatusAwsDeadlineCloudSearchApi Running = new("RUNNING");

    public static readonly StatusAwsDeadlineCloudSearchApi Idle = new("IDLE");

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
