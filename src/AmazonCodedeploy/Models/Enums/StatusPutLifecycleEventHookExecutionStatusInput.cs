using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

/// <summary>
/// The result of a Lambda function that validates a deployment lifecycle event. The values listed in Valid Values are valid for lifecycle statuses in general; however, only Succeeded and Failed can be passed successfully in your API call.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusPutLifecycleEventHookExecutionStatusInput>))]
public sealed class StatusPutLifecycleEventHookExecutionStatusInput : OpenStringEnum<StatusPutLifecycleEventHookExecutionStatusInput>
{
    private StatusPutLifecycleEventHookExecutionStatusInput(string value) : base(value)
    {
    }

    public static readonly StatusPutLifecycleEventHookExecutionStatusInput Pending = new("Pending");

    public static readonly StatusPutLifecycleEventHookExecutionStatusInput InProgress = new("InProgress");

    public static readonly StatusPutLifecycleEventHookExecutionStatusInput Succeeded = new("Succeeded");

    public static readonly StatusPutLifecycleEventHookExecutionStatusInput Failed = new("Failed");

    public static readonly StatusPutLifecycleEventHookExecutionStatusInput Skipped = new("Skipped");

    public static readonly StatusPutLifecycleEventHookExecutionStatusInput Unknown = new("Unknown");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onInProgress,
        Func<TResult> onSucceeded,
        Func<TResult> onFailed,
        Func<TResult> onSkipped,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == InProgress => onInProgress(),
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ when this == Skipped => onSkipped(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onInProgress,
        Action onSucceeded,
        Action onFailed,
        Action onSkipped,
        Action onUnknown,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == InProgress) onInProgress();
        else if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else if (this == Skipped) onSkipped();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
