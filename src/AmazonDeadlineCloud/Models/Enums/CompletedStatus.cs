using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The status of the session upon completion.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CompletedStatus>))]
public sealed class CompletedStatus : OpenStringEnum<CompletedStatus>
{
    private CompletedStatus(string value) : base(value)
    {
    }

    public static readonly CompletedStatus Succeeded = new("SUCCEEDED");

    public static readonly CompletedStatus Failed = new("FAILED");

    public static readonly CompletedStatus Interrupted = new("INTERRUPTED");

    public static readonly CompletedStatus Canceled = new("CANCELED");

    public static readonly CompletedStatus NeverAttempted = new("NEVER_ATTEMPTED");

    public TResult Match<TResult>(Func<TResult> onSucceeded,
        Func<TResult> onFailed,
        Func<TResult> onInterrupted,
        Func<TResult> onCanceled,
        Func<TResult> onNeverAttempted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ when this == Interrupted => onInterrupted(),
            _ when this == Canceled => onCanceled(),
            _ when this == NeverAttempted => onNeverAttempted(),
            _ => otherwise(Value)
        };

    public void Match(Action onSucceeded,
        Action onFailed,
        Action onInterrupted,
        Action onCanceled,
        Action onNeverAttempted,
        Action<string> otherwise)
    {
        if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else if (this == Interrupted) onInterrupted();
        else if (this == Canceled) onCanceled();
        else if (this == NeverAttempted) onNeverAttempted();
        else otherwise(Value);
    }
}
