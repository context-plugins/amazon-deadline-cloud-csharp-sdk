using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The error code.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Code>))]
public sealed class Code : OpenStringEnum<Code>
{
    private Code(string value) : base(value)
    {
    }

    public static readonly Code AccessDeniedException = new("AccessDeniedException");

    public static readonly Code InternalServerException = new("InternalServerException");

    public static readonly Code ValidationException = new("ValidationException");

    public static readonly Code ResourceNotFoundException = new("ResourceNotFoundException");

    public static readonly Code MaxPayloadSizeExceeded = new("MaxPayloadSizeExceeded");

    public static readonly Code ConflictException = new("ConflictException");

    public TResult Match<TResult>(Func<TResult> onAccessDeniedException,
        Func<TResult> onInternalServerException,
        Func<TResult> onValidationException,
        Func<TResult> onResourceNotFoundException,
        Func<TResult> onMaxPayloadSizeExceeded,
        Func<TResult> onConflictException,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AccessDeniedException => onAccessDeniedException(),
            _ when this == InternalServerException => onInternalServerException(),
            _ when this == ValidationException => onValidationException(),
            _ when this == ResourceNotFoundException => onResourceNotFoundException(),
            _ when this == MaxPayloadSizeExceeded => onMaxPayloadSizeExceeded(),
            _ when this == ConflictException => onConflictException(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccessDeniedException,
        Action onInternalServerException,
        Action onValidationException,
        Action onResourceNotFoundException,
        Action onMaxPayloadSizeExceeded,
        Action onConflictException,
        Action<string> otherwise)
    {
        if (this == AccessDeniedException) onAccessDeniedException();
        else if (this == InternalServerException) onInternalServerException();
        else if (this == ValidationException) onValidationException();
        else if (this == ResourceNotFoundException) onResourceNotFoundException();
        else if (this == MaxPayloadSizeExceeded) onMaxPayloadSizeExceeded();
        else if (this == ConflictException) onConflictException();
        else otherwise(Value);
    }
}
