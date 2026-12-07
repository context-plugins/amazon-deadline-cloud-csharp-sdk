using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// A description of the error.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReasonAwsDeadlineCloudFleetsApi>))]
public sealed class ReasonAwsDeadlineCloudFleetsApi : OpenStringEnum<ReasonAwsDeadlineCloudFleetsApi>
{
    private ReasonAwsDeadlineCloudFleetsApi(string value) : base(value)
    {
    }

    public static readonly ReasonAwsDeadlineCloudFleetsApi ConflictException = new("CONFLICT_EXCEPTION");

    public static readonly ReasonAwsDeadlineCloudFleetsApi ConcurrentModification = new("CONCURRENT_MODIFICATION");

    public static readonly ReasonAwsDeadlineCloudFleetsApi ResourceAlreadyExists = new("RESOURCE_ALREADY_EXISTS");

    public static readonly ReasonAwsDeadlineCloudFleetsApi ResourceInUse = new("RESOURCE_IN_USE");

    public static readonly ReasonAwsDeadlineCloudFleetsApi StatusConflict = new("STATUS_CONFLICT");

    public TResult Match<TResult>(Func<TResult> onConflictException,
        Func<TResult> onConcurrentModification,
        Func<TResult> onResourceAlreadyExists,
        Func<TResult> onResourceInUse,
        Func<TResult> onStatusConflict,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ConflictException => onConflictException(),
            _ when this == ConcurrentModification => onConcurrentModification(),
            _ when this == ResourceAlreadyExists => onResourceAlreadyExists(),
            _ when this == ResourceInUse => onResourceInUse(),
            _ when this == StatusConflict => onStatusConflict(),
            _ => otherwise(Value)
        };

    public void Match(Action onConflictException,
        Action onConcurrentModification,
        Action onResourceAlreadyExists,
        Action onResourceInUse,
        Action onStatusConflict,
        Action<string> otherwise)
    {
        if (this == ConflictException) onConflictException();
        else if (this == ConcurrentModification) onConcurrentModification();
        else if (this == ResourceAlreadyExists) onResourceAlreadyExists();
        else if (this == ResourceInUse) onResourceInUse();
        else if (this == StatusConflict) onStatusConflict();
        else otherwise(Value);
    }
}
