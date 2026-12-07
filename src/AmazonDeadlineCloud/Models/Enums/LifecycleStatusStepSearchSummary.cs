using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The life cycle status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LifecycleStatusStepSearchSummary>))]
public sealed class LifecycleStatusStepSearchSummary : OpenStringEnum<LifecycleStatusStepSearchSummary>
{
    private LifecycleStatusStepSearchSummary(string value) : base(value)
    {
    }

    public static readonly LifecycleStatusStepSearchSummary CreateComplete = new("CREATE_COMPLETE");

    public static readonly LifecycleStatusStepSearchSummary UpdateInProgress = new("UPDATE_IN_PROGRESS");

    public static readonly LifecycleStatusStepSearchSummary UpdateFailed = new("UPDATE_FAILED");

    public static readonly LifecycleStatusStepSearchSummary UpdateSucceeded = new("UPDATE_SUCCEEDED");

    public TResult Match<TResult>(Func<TResult> onCreateComplete,
        Func<TResult> onUpdateInProgress,
        Func<TResult> onUpdateFailed,
        Func<TResult> onUpdateSucceeded,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CreateComplete => onCreateComplete(),
            _ when this == UpdateInProgress => onUpdateInProgress(),
            _ when this == UpdateFailed => onUpdateFailed(),
            _ when this == UpdateSucceeded => onUpdateSucceeded(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreateComplete,
        Action onUpdateInProgress,
        Action onUpdateFailed,
        Action onUpdateSucceeded,
        Action<string> otherwise)
    {
        if (this == CreateComplete) onCreateComplete();
        else if (this == UpdateInProgress) onUpdateInProgress();
        else if (this == UpdateFailed) onUpdateFailed();
        else if (this == UpdateSucceeded) onUpdateSucceeded();
        else otherwise(Value);
    }
}
