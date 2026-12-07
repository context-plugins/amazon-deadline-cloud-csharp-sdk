using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The status of the fleet.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsDeadlineCloudFleetsApi>))]
public sealed class StatusAwsDeadlineCloudFleetsApi : OpenStringEnum<StatusAwsDeadlineCloudFleetsApi>
{
    private StatusAwsDeadlineCloudFleetsApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsDeadlineCloudFleetsApi Active = new("ACTIVE");

    public static readonly StatusAwsDeadlineCloudFleetsApi CreateInProgress = new("CREATE_IN_PROGRESS");

    public static readonly StatusAwsDeadlineCloudFleetsApi UpdateInProgress = new("UPDATE_IN_PROGRESS");

    public static readonly StatusAwsDeadlineCloudFleetsApi CreateFailed = new("CREATE_FAILED");

    public static readonly StatusAwsDeadlineCloudFleetsApi UpdateFailed = new("UPDATE_FAILED");

    public static readonly StatusAwsDeadlineCloudFleetsApi Suspended = new("SUSPENDED");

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
