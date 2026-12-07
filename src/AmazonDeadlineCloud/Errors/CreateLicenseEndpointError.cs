using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonDeadlineCloud.Core.ErrorResponse;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Errors;

public sealed class CreateLicenseEndpointError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<ConflictException> _conflictExceptionValue;

    private readonly Optional<InternalServerErrorException> _internalServerErrorExceptionValue;

    private readonly Optional<ServiceQuotaExceededExceptionAwsDeadlineCloudFleetsApi> _serviceQuotaExceededExceptionAwsDeadlineCloudFleetsApiValue;

    private readonly Optional<ThrottlingException> _throttlingExceptionValue;

    private readonly Optional<ValidationExceptionModel> _validationExceptionModelValue;

    private CreateLicenseEndpointError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<ConflictException> conflictExceptionValue,
        Optional<InternalServerErrorException> internalServerErrorExceptionValue,
        Optional<ServiceQuotaExceededExceptionAwsDeadlineCloudFleetsApi> serviceQuotaExceededExceptionAwsDeadlineCloudFleetsApiValue,
        Optional<ThrottlingException> throttlingExceptionValue,
        Optional<ValidationExceptionModel> validationExceptionModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _conflictExceptionValue = conflictExceptionValue;
        _internalServerErrorExceptionValue = internalServerErrorExceptionValue;
        _serviceQuotaExceededExceptionAwsDeadlineCloudFleetsApiValue =
            serviceQuotaExceededExceptionAwsDeadlineCloudFleetsApiValue;
        _throttlingExceptionValue = throttlingExceptionValue;
        _validationExceptionModelValue = validationExceptionModelValue;
    }

    private static CreateLicenseEndpointError AsAccessDeniedException(AccessDeniedException value) =>
        new(Optional<AccessDeniedException>.Some(value), default, default, default, default, default, default);

    private static CreateLicenseEndpointError AsConflictException(ConflictException value) =>
        new(default, Optional<ConflictException>.Some(value), default, default, default, default, default);

    private static CreateLicenseEndpointError AsInternalServerErrorException(InternalServerErrorException value) =>
        new(default, default, Optional<InternalServerErrorException>.Some(value), default, default, default, default);

    private static CreateLicenseEndpointError AsServiceQuotaExceededExceptionAwsDeadlineCloudFleetsApi(ServiceQuotaExceededExceptionAwsDeadlineCloudFleetsApi value) =>
        new(
            default,
            default,
            default,
            Optional<ServiceQuotaExceededExceptionAwsDeadlineCloudFleetsApi>.Some(value),
            default,
            default,
            default);

    private static CreateLicenseEndpointError AsThrottlingException(ThrottlingException value) =>
        new(default, default, default, default, Optional<ThrottlingException>.Some(value), default, default);

    private static CreateLicenseEndpointError AsValidationExceptionModel(ValidationExceptionModel value) =>
        new(default, default, default, default, default, Optional<ValidationExceptionModel>.Some(value), default);

    private static CreateLicenseEndpointError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetConflictException([NotNullWhen(true)] out ConflictException? value) =>
        _conflictExceptionValue.TryGetValue(out value);

    public bool TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value) =>
        _internalServerErrorExceptionValue.TryGetValue(out value);

    public bool TryGetServiceQuotaExceededExceptionAwsDeadlineCloudFleetsApi([NotNullWhen(true)] out ServiceQuotaExceededExceptionAwsDeadlineCloudFleetsApi? value) =>
        _serviceQuotaExceededExceptionAwsDeadlineCloudFleetsApiValue.TryGetValue(out value);

    public bool TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value) =>
        _throttlingExceptionValue.TryGetValue(out value);

    public bool TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value) =>
        _validationExceptionModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<ConflictException, TResult> onConflictException,
        Func<InternalServerErrorException, TResult> onInternalServerErrorException,
        Func<ServiceQuotaExceededExceptionAwsDeadlineCloudFleetsApi, TResult> onServiceQuotaExceededExceptionAwsDeadlineCloudFleetsApi,
        Func<ThrottlingException, TResult> onThrottlingException,
        Func<ValidationExceptionModel, TResult> onValidationExceptionModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessDeniedException(out var accessDeniedExceptionValue) => onAccessDeniedException(
                accessDeniedExceptionValue),
            _ when TryGetConflictException(out var conflictExceptionValue) => onConflictException(
                conflictExceptionValue),
            _ when TryGetInternalServerErrorException(
                out var internalServerErrorExceptionValue) => onInternalServerErrorException(
                internalServerErrorExceptionValue),
            _ when TryGetServiceQuotaExceededExceptionAwsDeadlineCloudFleetsApi(
                out var serviceQuotaExceededExceptionAwsDeadlineCloudFleetsApiValue) => onServiceQuotaExceededExceptionAwsDeadlineCloudFleetsApi(
                serviceQuotaExceededExceptionAwsDeadlineCloudFleetsApiValue),
            _ when TryGetThrottlingException(out var throttlingExceptionValue) => onThrottlingException(
                throttlingExceptionValue),
            _ when TryGetValidationExceptionModel(out var validationExceptionModelValue) => onValidationExceptionModel(
                validationExceptionModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateLicenseEndpointError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<ConflictException> onConflictException,
        Action<InternalServerErrorException> onInternalServerErrorException,
        Action<ServiceQuotaExceededExceptionAwsDeadlineCloudFleetsApi> onServiceQuotaExceededExceptionAwsDeadlineCloudFleetsApi,
        Action<ThrottlingException> onThrottlingException,
        Action<ValidationExceptionModel> onValidationExceptionModel,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetConflictException(out var conflictExceptionValue)) onConflictException(conflictExceptionValue);
        else if (TryGetInternalServerErrorException(
            out var internalServerErrorExceptionValue)) onInternalServerErrorException(
            internalServerErrorExceptionValue);
        else if (TryGetServiceQuotaExceededExceptionAwsDeadlineCloudFleetsApi(
            out var serviceQuotaExceededExceptionAwsDeadlineCloudFleetsApiValue)) onServiceQuotaExceededExceptionAwsDeadlineCloudFleetsApi(
            serviceQuotaExceededExceptionAwsDeadlineCloudFleetsApiValue);
        else if (TryGetThrottlingException(out var throttlingExceptionValue)) onThrottlingException(
            throttlingExceptionValue);
        else if (TryGetValidationExceptionModel(out var validationExceptionModelValue)) onValidationExceptionModel(
            validationExceptionModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateLicenseEndpointError)} holds no value.");
    }

    private static Task<CreateLicenseEndpointError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ValidationExceptionModel>().As(AsValidationExceptionModel),
            402 => response.Json<ServiceQuotaExceededExceptionAwsDeadlineCloudFleetsApi>().As(
                AsServiceQuotaExceededExceptionAwsDeadlineCloudFleetsApi),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            409 => response.Json<ConflictException>().As(AsConflictException),
            429 => response.Json<ThrottlingException>().As(AsThrottlingException),
            500 => response.Json<InternalServerErrorException>().As(AsInternalServerErrorException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateLicenseEndpointError> Response { get; } = new(Create);
}
