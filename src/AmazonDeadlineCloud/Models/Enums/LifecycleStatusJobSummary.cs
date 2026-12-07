using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The life cycle status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LifecycleStatusJobSummary>))]
public sealed class LifecycleStatusJobSummary : OpenStringEnum<LifecycleStatusJobSummary>
{
    private LifecycleStatusJobSummary(string value) : base(value)
    {
    }

    public static readonly LifecycleStatusJobSummary CreateInProgress = new("CREATE_IN_PROGRESS");

    public static readonly LifecycleStatusJobSummary CreateFailed = new("CREATE_FAILED");

    public static readonly LifecycleStatusJobSummary CreateComplete = new("CREATE_COMPLETE");

    public static readonly LifecycleStatusJobSummary UploadInProgress = new("UPLOAD_IN_PROGRESS");

    public static readonly LifecycleStatusJobSummary UploadFailed = new("UPLOAD_FAILED");

    public static readonly LifecycleStatusJobSummary UpdateInProgress = new("UPDATE_IN_PROGRESS");

    public static readonly LifecycleStatusJobSummary UpdateFailed = new("UPDATE_FAILED");

    public static readonly LifecycleStatusJobSummary UpdateSucceeded = new("UPDATE_SUCCEEDED");

    public static readonly LifecycleStatusJobSummary Archived = new("ARCHIVED");

    public TResult Match<TResult>(Func<TResult> onCreateInProgress,
        Func<TResult> onCreateFailed,
        Func<TResult> onCreateComplete,
        Func<TResult> onUploadInProgress,
        Func<TResult> onUploadFailed,
        Func<TResult> onUpdateInProgress,
        Func<TResult> onUpdateFailed,
        Func<TResult> onUpdateSucceeded,
        Func<TResult> onArchived,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CreateInProgress => onCreateInProgress(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == CreateComplete => onCreateComplete(),
            _ when this == UploadInProgress => onUploadInProgress(),
            _ when this == UploadFailed => onUploadFailed(),
            _ when this == UpdateInProgress => onUpdateInProgress(),
            _ when this == UpdateFailed => onUpdateFailed(),
            _ when this == UpdateSucceeded => onUpdateSucceeded(),
            _ when this == Archived => onArchived(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreateInProgress,
        Action onCreateFailed,
        Action onCreateComplete,
        Action onUploadInProgress,
        Action onUploadFailed,
        Action onUpdateInProgress,
        Action onUpdateFailed,
        Action onUpdateSucceeded,
        Action onArchived,
        Action<string> otherwise)
    {
        if (this == CreateInProgress) onCreateInProgress();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == CreateComplete) onCreateComplete();
        else if (this == UploadInProgress) onUploadInProgress();
        else if (this == UploadFailed) onUploadFailed();
        else if (this == UpdateInProgress) onUpdateInProgress();
        else if (this == UpdateFailed) onUpdateFailed();
        else if (this == UpdateSucceeded) onUpdateSucceeded();
        else if (this == Archived) onArchived();
        else otherwise(Value);
    }
}
