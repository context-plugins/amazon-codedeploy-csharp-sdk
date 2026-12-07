using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonCodedeploy.Core.ErrorResponse;
using AmazonCodedeploy.Core.Models;

namespace AmazonCodedeploy.Errors;

public sealed class RemoveTagsFromOnPremisesInstancesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private RemoveTagsFromOnPremisesInstancesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static RemoveTagsFromOnPremisesInstancesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static RemoveTagsFromOnPremisesInstancesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<RawError, TResult> onNoContent, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(RemoveTagsFromOnPremisesInstancesError)} holds no value.")
        };

    public void Match(Action<RawError> onNoContent, Action<RawError> otherwise)
    {
        if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RemoveTagsFromOnPremisesInstancesError)} holds no value.");
    }

    private static Task<RemoveTagsFromOnPremisesInstancesError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RemoveTagsFromOnPremisesInstancesError> Response { get; } = new(Create);
}
