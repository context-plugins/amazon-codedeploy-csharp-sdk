using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

/// <summary>
/// The deployment lifecycle event status: Pending: The deployment lifecycle event is pending. InProgress: The deployment lifecycle event is in progress. Succeeded: The deployment lifecycle event ran successfully. Failed: The deployment lifecycle event has failed. Skipped: The deployment lifecycle event has been skipped. Unknown: The deployment lifecycle event is unknown.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusLifecycleEvent>))]
public sealed class StatusLifecycleEvent : OpenStringEnum<StatusLifecycleEvent>
{
    private StatusLifecycleEvent(string value) : base(value)
    {
    }

    public static readonly StatusLifecycleEvent Pending = new("Pending");

    public static readonly StatusLifecycleEvent InProgress = new("InProgress");

    public static readonly StatusLifecycleEvent Succeeded = new("Succeeded");

    public static readonly StatusLifecycleEvent Failed = new("Failed");

    public static readonly StatusLifecycleEvent Skipped = new("Skipped");

    public static readonly StatusLifecycleEvent Unknown = new("Unknown");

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
