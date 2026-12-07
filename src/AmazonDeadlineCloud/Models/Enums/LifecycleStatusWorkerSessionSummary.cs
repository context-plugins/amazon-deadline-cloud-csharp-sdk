using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The life cycle status for the worker's session.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LifecycleStatusWorkerSessionSummary>))]
public sealed class LifecycleStatusWorkerSessionSummary : OpenStringEnum<LifecycleStatusWorkerSessionSummary>
{
    private LifecycleStatusWorkerSessionSummary(string value) : base(value)
    {
    }

    public static readonly LifecycleStatusWorkerSessionSummary Started = new("STARTED");

    public static readonly LifecycleStatusWorkerSessionSummary UpdateInProgress = new("UPDATE_IN_PROGRESS");

    public static readonly LifecycleStatusWorkerSessionSummary UpdateSucceeded = new("UPDATE_SUCCEEDED");

    public static readonly LifecycleStatusWorkerSessionSummary UpdateFailed = new("UPDATE_FAILED");

    public static readonly LifecycleStatusWorkerSessionSummary Ended = new("ENDED");

    public TResult Match<TResult>(Func<TResult> onStarted,
        Func<TResult> onUpdateInProgress,
        Func<TResult> onUpdateSucceeded,
        Func<TResult> onUpdateFailed,
        Func<TResult> onEnded,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Started => onStarted(),
            _ when this == UpdateInProgress => onUpdateInProgress(),
            _ when this == UpdateSucceeded => onUpdateSucceeded(),
            _ when this == UpdateFailed => onUpdateFailed(),
            _ when this == Ended => onEnded(),
            _ => otherwise(Value)
        };

    public void Match(Action onStarted,
        Action onUpdateInProgress,
        Action onUpdateSucceeded,
        Action onUpdateFailed,
        Action onEnded,
        Action<string> otherwise)
    {
        if (this == Started) onStarted();
        else if (this == UpdateInProgress) onUpdateInProgress();
        else if (this == UpdateSucceeded) onUpdateSucceeded();
        else if (this == UpdateFailed) onUpdateFailed();
        else if (this == Ended) onEnded();
        else otherwise(Value);
    }
}
