using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

/// <summary>
/// The status of an CloudFormation blue/green deployment's target application.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCloudFormationTarget>))]
public sealed class StatusCloudFormationTarget : OpenStringEnum<StatusCloudFormationTarget>
{
    private StatusCloudFormationTarget(string value) : base(value)
    {
    }

    public static readonly StatusCloudFormationTarget Pending = new("Pending");

    public static readonly StatusCloudFormationTarget InProgress = new("InProgress");

    public static readonly StatusCloudFormationTarget Succeeded = new("Succeeded");

    public static readonly StatusCloudFormationTarget Failed = new("Failed");

    public static readonly StatusCloudFormationTarget Skipped = new("Skipped");

    public static readonly StatusCloudFormationTarget Unknown = new("Unknown");

    public static readonly StatusCloudFormationTarget Ready = new("Ready");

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
