using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonDeadlineCloud.Core.ErrorResponse;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Errors;

public sealed class AssociateMemberToQueueError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<InternalServerErrorException> _internalServerErrorExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private readonly Optional<ServiceQuotaExceededExceptionAwsDeadlineCloudFleetsApi> _serviceQuotaExceededExceptionAwsDeadlineCloudFleetsApiValue;

    private readonly Optional<ThrottlingException> _throttlingExceptionValue;

    private readonly Optional<ValidationExceptionModel> _validationExceptionModelValue;

    private AssociateMemberToQueueError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<InternalServerErrorException> internalServerErrorExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<ServiceQuotaExceededExceptionAwsDeadlineCloudFleetsApi> serviceQuotaExceededExceptionAwsDeadlineCloudFleetsApiValue,
        Optional<ThrottlingException> throttlingExceptionValue,
        Optional<ValidationExceptionModel> validationExceptionModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _internalServerErrorExceptionValue = internalServerErrorExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
        _serviceQuotaExceededExceptionAwsDeadlineCloudFleetsApiValue =
            serviceQuotaExceededExceptionAwsDeadlineCloudFleetsApiValue;
        _throttlingExceptionValue = throttlingExceptionValue;
        _validationExceptionModelValue = validationExceptionModelValue;
    }

    private static AssociateMemberToQueueError AsAccessDeniedException(AccessDeniedException value) =>
        new(Optional<AccessDeniedException>.Some(value), default, default, default, default, default, default);

    private static AssociateMemberToQueueError AsInternalServerErrorException(InternalServerErrorException value) =>
        new(default, Optional<InternalServerErrorException>.Some(value), default, default, default, default, default);

    private static AssociateMemberToQueueError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(default, default, Optional<ResourceNotFoundException>.Some(value), default, default, default, default);

    private static AssociateMemberToQueueError AsServiceQuotaExceededExceptionAwsDeadlineCloudFleetsApi(ServiceQuotaExceededExceptionAwsDeadlineCloudFleetsApi value) =>
        new(
            default,
            default,
            default,
            Optional<ServiceQuotaExceededExceptionAwsDeadlineCloudFleetsApi>.Some(value),
            default,
            default,
            default);

    private static AssociateMemberToQueueError AsThrottlingException(ThrottlingException value) =>
        new(default, default, default, default, Optional<ThrottlingException>.Some(value), default, default);

    private static AssociateMemberToQueueError AsValidationExceptionModel(ValidationExceptionModel value) =>
        new(default, default, default, default, default, Optional<ValidationExceptionModel>.Some(value), default);

    private static AssociateMemberToQueueError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value) =>
        _internalServerErrorExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetServiceQuotaExceededExceptionAwsDeadlineCloudFleetsApi([NotNullWhen(true)] out ServiceQuotaExceededExceptionAwsDeadlineCloudFleetsApi? value) =>
        _serviceQuotaExceededExceptionAwsDeadlineCloudFleetsApiValue.TryGetValue(out value);

    public bool TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value) =>
        _throttlingExceptionValue.TryGetValue(out value);

    public bool TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value) =>
        _validationExceptionModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<InternalServerErrorException, TResult> onInternalServerErrorException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<ServiceQuotaExceededExceptionAwsDeadlineCloudFleetsApi, TResult> onServiceQuotaExceededExceptionAwsDeadlineCloudFleetsApi,
        Func<ThrottlingException, TResult> onThrottlingException,
        Func<ValidationExceptionModel, TResult> onValidationExceptionModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessDeniedException(out var accessDeniedExceptionValue) => onAccessDeniedException(
                accessDeniedExceptionValue),
            _ when TryGetInternalServerErrorException(
                out var internalServerErrorExceptionValue) => onInternalServerErrorException(
                internalServerErrorExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetServiceQuotaExceededExceptionAwsDeadlineCloudFleetsApi(
                out var serviceQuotaExceededExceptionAwsDeadlineCloudFleetsApiValue) => onServiceQuotaExceededExceptionAwsDeadlineCloudFleetsApi(
                serviceQuotaExceededExceptionAwsDeadlineCloudFleetsApiValue),
            _ when TryGetThrottlingException(out var throttlingExceptionValue) => onThrottlingException(
                throttlingExceptionValue),
            _ when TryGetValidationExceptionModel(out var validationExceptionModelValue) => onValidationExceptionModel(
                validationExceptionModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(AssociateMemberToQueueError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<InternalServerErrorException> onInternalServerErrorException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<ServiceQuotaExceededExceptionAwsDeadlineCloudFleetsApi> onServiceQuotaExceededExceptionAwsDeadlineCloudFleetsApi,
        Action<ThrottlingException> onThrottlingException,
        Action<ValidationExceptionModel> onValidationExceptionModel,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetInternalServerErrorException(
            out var internalServerErrorExceptionValue)) onInternalServerErrorException(
            internalServerErrorExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetServiceQuotaExceededExceptionAwsDeadlineCloudFleetsApi(
            out var serviceQuotaExceededExceptionAwsDeadlineCloudFleetsApiValue)) onServiceQuotaExceededExceptionAwsDeadlineCloudFleetsApi(
            serviceQuotaExceededExceptionAwsDeadlineCloudFleetsApiValue);
        else if (TryGetThrottlingException(out var throttlingExceptionValue)) onThrottlingException(
            throttlingExceptionValue);
        else if (TryGetValidationExceptionModel(out var validationExceptionModelValue)) onValidationExceptionModel(
            validationExceptionModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(AssociateMemberToQueueError)} holds no value.");
    }

    private static Task<AssociateMemberToQueueError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ValidationExceptionModel>().As(AsValidationExceptionModel),
            402 => response.Json<ServiceQuotaExceededExceptionAwsDeadlineCloudFleetsApi>().As(
                AsServiceQuotaExceededExceptionAwsDeadlineCloudFleetsApi),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            429 => response.Json<ThrottlingException>().As(AsThrottlingException),
            500 => response.Json<InternalServerErrorException>().As(AsInternalServerErrorException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<AssociateMemberToQueueError> Response { get; } = new(Create);
}
