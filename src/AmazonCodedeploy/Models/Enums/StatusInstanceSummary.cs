using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

/// <summary>
/// The deployment status for this instance: Pending: The deployment is pending for this instance. In Progress: The deployment is in progress for this instance. Succeeded: The deployment has succeeded for this instance. Failed: The deployment has failed for this instance. Skipped: The deployment has been skipped for this instance. Unknown: The deployment status is unknown for this instance.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusInstanceSummary>))]
public sealed class StatusInstanceSummary : OpenStringEnum<StatusInstanceSummary>
{
    private StatusInstanceSummary(string value) : base(value)
    {
    }

    public static readonly StatusInstanceSummary Pending = new("Pending");

    public static readonly StatusInstanceSummary InProgress = new("InProgress");

    public static readonly StatusInstanceSummary Succeeded = new("Succeeded");

    public static readonly StatusInstanceSummary Failed = new("Failed");

    public static readonly StatusInstanceSummary Skipped = new("Skipped");

    public static readonly StatusInstanceSummary Unknown = new("Unknown");

    public static readonly StatusInstanceSummary Ready = new("Ready");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onInProgress,
        Func<TResult> onSucceeded,
        Func<TResult> onFailed,
        Func<TResult> onSkipped,
        Func<TResult> onUnknown,
        Func<TResult> onReady,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == InProgress => onInProgress(),
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ when this == Skipped => onSkipped(),
            _ when this == Unknown => onUnknown(),
            _ when this == Ready => onReady(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onInProgress,
        Action onSucceeded,
        Action onFailed,
        Action onSkipped,
        Action onUnknown,
        Action onReady,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == InProgress) onInProgress();
        else if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else if (this == Skipped) onSkipped();
        else if (this == Unknown) onUnknown();
        else if (this == Ready) onReady();
        else otherwise(Value);
    }
}
