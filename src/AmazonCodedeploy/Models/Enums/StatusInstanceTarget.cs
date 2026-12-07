using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

/// <summary>
/// The status an EC2/On-premises deployment's target instance.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusInstanceTarget>))]
public sealed class StatusInstanceTarget : OpenStringEnum<StatusInstanceTarget>
{
    private StatusInstanceTarget(string value) : base(value)
    {
    }

    public static readonly StatusInstanceTarget Pending = new("Pending");

    public static readonly StatusInstanceTarget InProgress = new("InProgress");

    public static readonly StatusInstanceTarget Succeeded = new("Succeeded");

    public static readonly StatusInstanceTarget Failed = new("Failed");

    public static readonly StatusInstanceTarget Skipped = new("Skipped");

    public static readonly StatusInstanceTarget Unknown = new("Unknown");

    public static readonly StatusInstanceTarget Ready = new("Ready");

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
