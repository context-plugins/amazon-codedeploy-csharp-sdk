using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

/// <summary>
/// The current state of the deployment as a whole.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusDeploymentInfo>))]
public sealed class StatusDeploymentInfo : OpenStringEnum<StatusDeploymentInfo>
{
    private StatusDeploymentInfo(string value) : base(value)
    {
    }

    public static readonly StatusDeploymentInfo Created = new("Created");

    public static readonly StatusDeploymentInfo Queued = new("Queued");

    public static readonly StatusDeploymentInfo InProgress = new("InProgress");

    public static readonly StatusDeploymentInfo Baking = new("Baking");

    public static readonly StatusDeploymentInfo Succeeded = new("Succeeded");

    public static readonly StatusDeploymentInfo Failed = new("Failed");

    public static readonly StatusDeploymentInfo Stopped = new("Stopped");

    public static readonly StatusDeploymentInfo Ready = new("Ready");

    public TResult Match<TResult>(Func<TResult> onCreated,
        Func<TResult> onQueued,
        Func<TResult> onInProgress,
        Func<TResult> onBaking,
        Func<TResult> onSucceeded,
        Func<TResult> onFailed,
        Func<TResult> onStopped,
        Func<TResult> onReady,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Created => onCreated(),
            _ when this == Queued => onQueued(),
            _ when this == InProgress => onInProgress(),
            _ when this == Baking => onBaking(),
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ when this == Stopped => onStopped(),
            _ when this == Ready => onReady(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreated,
        Action onQueued,
        Action onInProgress,
        Action onBaking,
        Action onSucceeded,
        Action onFailed,
        Action onStopped,
        Action onReady,
        Action<string> otherwise)
    {
        if (this == Created) onCreated();
        else if (this == Queued) onQueued();
        else if (this == InProgress) onInProgress();
        else if (this == Baking) onBaking();
        else if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else if (this == Stopped) onStopped();
        else if (this == Ready) onReady();
        else otherwise(Value);
    }
}
