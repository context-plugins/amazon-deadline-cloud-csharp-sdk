using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonDeadlineCloud.Core.ErrorResponse;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Errors;

public sealed class ListAvailableMeteredProductsError : ApiError
{
    private readonly Optional<InternalServerErrorException> _internalServerErrorExceptionValue;

    private readonly Optional<ThrottlingException> _throttlingExceptionValue;

    private ListAvailableMeteredProductsError(Optional<InternalServerErrorException> internalServerErrorExceptionValue,
        Optional<ThrottlingException> throttlingExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _internalServerErrorExceptionValue = internalServerErrorExceptionValue;
        _throttlingExceptionValue = throttlingExceptionValue;
    }

    private static ListAvailableMeteredProductsError AsInternalServerErrorException(InternalServerErrorException value) =>
        new(Optional<InternalServerErrorException>.Some(value), default, default);

    private static ListAvailableMeteredProductsError AsThrottlingException(ThrottlingException value) =>
        new(default, Optional<ThrottlingException>.Some(value), default);

    private static ListAvailableMeteredProductsError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value) =>
        _internalServerErrorExceptionValue.TryGetValue(out value);

    public bool TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value) =>
        _throttlingExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<InternalServerErrorException, TResult> onInternalServerErrorException,
        Func<ThrottlingException, TResult> onThrottlingException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInternalServerErrorException(
                out var internalServerErrorExceptionValue) => onInternalServerErrorException(
                internalServerErrorExceptionValue),
            _ when TryGetThrottlingException(out var throttlingExceptionValue) => onThrottlingException(
                throttlingExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ListAvailableMeteredProductsError)} holds no value.")
        };

    public void Match(Action<InternalServerErrorException> onInternalServerErrorException,
        Action<ThrottlingException> onThrottlingException,
        Action<RawError> otherwise)
    {
        if (TryGetInternalServerErrorException(
            out var internalServerErrorExceptionValue)) onInternalServerErrorException(
            internalServerErrorExceptionValue);
        else if (TryGetThrottlingException(out var throttlingExceptionValue)) onThrottlingException(
            throttlingExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ListAvailableMeteredProductsError)} holds no value.");
    }

    private static Task<ListAvailableMeteredProductsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            429 => response.Json<ThrottlingException>().As(AsThrottlingException),
            500 => response.Json<InternalServerErrorException>().As(AsInternalServerErrorException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListAvailableMeteredProductsError> Response { get; } = new(Create);
}
