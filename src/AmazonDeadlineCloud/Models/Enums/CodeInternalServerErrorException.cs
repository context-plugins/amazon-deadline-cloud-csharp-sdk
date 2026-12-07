using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The error code.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodeInternalServerErrorException>))]
public sealed class CodeInternalServerErrorException : OpenStringEnum<CodeInternalServerErrorException>
{
    private CodeInternalServerErrorException(string value) : base(value)
    {
    }

    public static readonly CodeInternalServerErrorException InternalServerErrorException = new(
        "InternalServerErrorException");

    public static readonly CodeInternalServerErrorException ResourceNotFoundException = new(
        "ResourceNotFoundException");

    public static readonly CodeInternalServerErrorException ValidationException = new("ValidationException");

    public static readonly CodeInternalServerErrorException AccessDeniedException = new("AccessDeniedException");

    public static readonly CodeInternalServerErrorException ThrottlingException = new("ThrottlingException");

    public TResult Match<TResult>(Func<TResult> onInternalServerErrorException,
        Func<TResult> onResourceNotFoundException,
        Func<TResult> onValidationException,
        Func<TResult> onAccessDeniedException,
        Func<TResult> onThrottlingException,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InternalServerErrorException => onInternalServerErrorException(),
            _ when this == ResourceNotFoundException => onResourceNotFoundException(),
            _ when this == ValidationException => onValidationException(),
            _ when this == AccessDeniedException => onAccessDeniedException(),
            _ when this == ThrottlingException => onThrottlingException(),
            _ => otherwise(Value)
        };

    public void Match(Action onInternalServerErrorException,
        Action onResourceNotFoundException,
        Action onValidationException,
        Action onAccessDeniedException,
        Action onThrottlingException,
        Action<string> otherwise)
    {
        if (this == InternalServerErrorException) onInternalServerErrorException();
        else if (this == ResourceNotFoundException) onResourceNotFoundException();
        else if (this == ValidationException) onValidationException();
        else if (this == AccessDeniedException) onAccessDeniedException();
        else if (this == ThrottlingException) onThrottlingException();
        else otherwise(Value);
    }
}
