using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The error code.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodeInternalServerErrorExceptionWithoutAccessDeniedException>))]
public sealed class CodeInternalServerErrorExceptionWithoutAccessDeniedException : OpenStringEnum<CodeInternalServerErrorExceptionWithoutAccessDeniedException>
{
    private CodeInternalServerErrorExceptionWithoutAccessDeniedException(string value) : base(value)
    {
    }

    public static readonly CodeInternalServerErrorExceptionWithoutAccessDeniedException InternalServerErrorException = new(
        "InternalServerErrorException");

    public static readonly CodeInternalServerErrorExceptionWithoutAccessDeniedException ResourceNotFoundException = new(
        "ResourceNotFoundException");

    public static readonly CodeInternalServerErrorExceptionWithoutAccessDeniedException ValidationException = new(
        "ValidationException");

    public TResult Match<TResult>(Func<TResult> onInternalServerErrorException,
        Func<TResult> onResourceNotFoundException,
        Func<TResult> onValidationException,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InternalServerErrorException => onInternalServerErrorException(),
            _ when this == ResourceNotFoundException => onResourceNotFoundException(),
            _ when this == ValidationException => onValidationException(),
            _ => otherwise(Value)
        };

    public void Match(Action onInternalServerErrorException,
        Action onResourceNotFoundException,
        Action onValidationException,
        Action<string> otherwise)
    {
        if (this == InternalServerErrorException) onInternalServerErrorException();
        else if (this == ResourceNotFoundException) onResourceNotFoundException();
        else if (this == ValidationException) onValidationException();
        else otherwise(Value);
    }
}
