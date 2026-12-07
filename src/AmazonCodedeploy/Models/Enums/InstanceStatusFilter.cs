using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<InstanceStatusFilter>))]
public sealed class InstanceStatusFilter : OpenStringEnum<InstanceStatusFilter>
{
    private InstanceStatusFilter(string value) : base(value)
    {
    }

    public static readonly InstanceStatusFilter Pending = new("Pending");

    public static readonly InstanceStatusFilter InProgress = new("InProgress");

    public static readonly InstanceStatusFilter Succeeded = new("Succeeded");

    public static readonly InstanceStatusFilter Failed = new("Failed");

    public static readonly InstanceStatusFilter Skipped = new("Skipped");

    public static readonly InstanceStatusFilter Unknown = new("Unknown");

    public static readonly InstanceStatusFilter Ready = new("Ready");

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
