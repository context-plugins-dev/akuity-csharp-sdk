using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Akuity.Core.ErrorResponse;
using Akuity.Core.Models;
using Akuity.Models;

namespace Akuity.Errors;

public sealed class AuthServiceRefreshAccessTokenError : ApiError
{
    private readonly Optional<GoogleRpcStatus> _googleRpcStatusValue;

    private AuthServiceRefreshAccessTokenError(Optional<GoogleRpcStatus> googleRpcStatusValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _googleRpcStatusValue = googleRpcStatusValue;
    }

    private static AuthServiceRefreshAccessTokenError AsGoogleRpcStatus(GoogleRpcStatus value) =>
        new(Optional<GoogleRpcStatus>.Some(value), default);

    private static AuthServiceRefreshAccessTokenError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value) =>
        _googleRpcStatusValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<GoogleRpcStatus, TResult> onGoogleRpcStatus,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetGoogleRpcStatus(out var googleRpcStatusValue) => onGoogleRpcStatus(googleRpcStatusValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(AuthServiceRefreshAccessTokenError)} holds no value.")
        };

    public void Match(Action<GoogleRpcStatus> onGoogleRpcStatus, Action<RawError> otherwise)
    {
        if (TryGetGoogleRpcStatus(out var googleRpcStatusValue)) onGoogleRpcStatus(googleRpcStatusValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(AuthServiceRefreshAccessTokenError)} holds no value.");
    }

    private static Task<AuthServiceRefreshAccessTokenError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 or 403 or 404 => response.Json<GoogleRpcStatus>().As(AsGoogleRpcStatus),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<AuthServiceRefreshAccessTokenError> Response { get; } = new(Create);
}
