using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusListFleets>))]
public sealed class StatusListFleets : OpenStringEnum<StatusListFleets>
{
    private StatusListFleets(string value) : base(value)
    {
    }

    public static readonly StatusListFleets Active = new("ACTIVE");

    public static readonly StatusListFleets CreateInProgress = new("CREATE_IN_PROGRESS");

    public static readonly StatusListFleets UpdateInProgress = new("UPDATE_IN_PROGRESS");

    public static readonly StatusListFleets CreateFailed = new("CREATE_FAILED");

    public static readonly StatusListFleets UpdateFailed = new("UPDATE_FAILED");

    public static readonly StatusListFleets Suspended = new("SUSPENDED");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onCreateInProgress,
        Func<TResult> onUpdateInProgress,
        Func<TResult> onCreateFailed,
        Func<TResult> onUpdateFailed,
        Func<TResult> onSuspended,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == CreateInProgress => onCreateInProgress(),
            _ when this == UpdateInProgress => onUpdateInProgress(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == UpdateFailed => onUpdateFailed(),
            _ when this == Suspended => onSuspended(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onCreateInProgress,
        Action onUpdateInProgress,
        Action onCreateFailed,
        Action onUpdateFailed,
        Action onSuspended,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == CreateInProgress) onCreateInProgress();
        else if (this == UpdateInProgress) onUpdateInProgress();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == UpdateFailed) onUpdateFailed();
        else if (this == Suspended) onSuspended();
        else otherwise(Value);
    }
}
