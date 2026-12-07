using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The status to update the worker to.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DesiredWorkerStatus>))]
public sealed class DesiredWorkerStatus : OpenStringEnum<DesiredWorkerStatus>
{
    private DesiredWorkerStatus(string value) : base(value)
    {
    }

    public static readonly DesiredWorkerStatus Stopped = new("STOPPED");

    public TResult Match<TResult>(Func<TResult> onStopped, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Stopped => onStopped(),
            _ => otherwise(Value)
        };

    public void Match(Action onStopped, Action<string> otherwise)
    {
        if (this == Stopped) onStopped();
        else otherwise(Value);
    }
}
