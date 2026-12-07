using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The error code.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodeInternalServerErrorExceptionConflictException>))]
public sealed class CodeInternalServerErrorExceptionConflictException : OpenStringEnum<CodeInternalServerErrorExceptionConflictException>
{
    private CodeInternalServerErrorExceptionConflictException(string value) : base(value)
    {
    }

    public static readonly CodeInternalServerErrorExceptionConflictException ConflictException = new(
        "ConflictException");

    public static readonly CodeInternalServerErrorExceptionConflictException InternalServerErrorException = new(
        "InternalServerErrorException");

    public static readonly CodeInternalServerErrorExceptionConflictException ResourceNotFoundException = new(
        "ResourceNotFoundException");

    public static readonly CodeInternalServerErrorExceptionConflictException ValidationException = new(
        "ValidationException");

    public static readonly CodeInternalServerErrorExceptionConflictException AccessDeniedException = new(
        "AccessDeniedException");

    public static readonly CodeInternalServerErrorExceptionConflictException ThrottlingException = new(
        "ThrottlingException");

    public TResult Match<TResult>(Func<TResult> onConflictException,
        Func<TResult> onInternalServerErrorException,
        Func<TResult> onResourceNotFoundException,
        Func<TResult> onValidationException,
        Func<TResult> onAccessDeniedException,
        Func<TResult> onThrottlingException,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ConflictException => onConflictException(),
            _ when this == InternalServerErrorException => onInternalServerErrorException(),
            _ when this == ResourceNotFoundException => onResourceNotFoundException(),
            _ when this == ValidationException => onValidationException(),
            _ when this == AccessDeniedException => onAccessDeniedException(),
            _ when this == ThrottlingException => onThrottlingException(),
            _ => otherwise(Value)
        };

    public void Match(Action onConflictException,
        Action onInternalServerErrorException,
        Action onResourceNotFoundException,
        Action onValidationException,
        Action onAccessDeniedException,
        Action onThrottlingException,
        Action<string> otherwise)
    {
        if (this == ConflictException) onConflictException();
        else if (this == InternalServerErrorException) onInternalServerErrorException();
        else if (this == ResourceNotFoundException) onResourceNotFoundException();
        else if (this == ValidationException) onValidationException();
        else if (this == AccessDeniedException) onAccessDeniedException();
        else if (this == ThrottlingException) onThrottlingException();
        else otherwise(Value);
    }
}
