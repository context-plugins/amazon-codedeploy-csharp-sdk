using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TriggerEvent>))]
public sealed class TriggerEvent : OpenStringEnum<TriggerEvent>
{
    private TriggerEvent(string value) : base(value)
    {
    }

    public static readonly TriggerEvent DeploymentStart = new("DeploymentStart");

    public static readonly TriggerEvent DeploymentSuccess = new("DeploymentSuccess");

    public static readonly TriggerEvent DeploymentFailure = new("DeploymentFailure");

    public static readonly TriggerEvent DeploymentStop = new("DeploymentStop");

    public static readonly TriggerEvent DeploymentRollback = new("DeploymentRollback");

    public static readonly TriggerEvent DeploymentReady = new("DeploymentReady");

    public static readonly TriggerEvent InstanceStart = new("InstanceStart");

    public static readonly TriggerEvent InstanceSuccess = new("InstanceSuccess");

    public static readonly TriggerEvent InstanceFailure = new("InstanceFailure");

    public static readonly TriggerEvent InstanceReady = new("InstanceReady");

    public TResult Match<TResult>(Func<TResult> onDeploymentStart,
        Func<TResult> onDeploymentSuccess,
        Func<TResult> onDeploymentFailure,
        Func<TResult> onDeploymentStop,
        Func<TResult> onDeploymentRollback,
        Func<TResult> onDeploymentReady,
        Func<TResult> onInstanceStart,
        Func<TResult> onInstanceSuccess,
        Func<TResult> onInstanceFailure,
        Func<TResult> onInstanceReady,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DeploymentStart => onDeploymentStart(),
            _ when this == DeploymentSuccess => onDeploymentSuccess(),
            _ when this == DeploymentFailure => onDeploymentFailure(),
            _ when this == DeploymentStop => onDeploymentStop(),
            _ when this == DeploymentRollback => onDeploymentRollback(),
            _ when this == DeploymentReady => onDeploymentReady(),
            _ when this == InstanceStart => onInstanceStart(),
            _ when this == InstanceSuccess => onInstanceSuccess(),
            _ when this == InstanceFailure => onInstanceFailure(),
            _ when this == InstanceReady => onInstanceReady(),
            _ => otherwise(Value)
        };

    public void Match(Action onDeploymentStart,
        Action onDeploymentSuccess,
        Action onDeploymentFailure,
        Action onDeploymentStop,
        Action onDeploymentRollback,
        Action onDeploymentReady,
        Action onInstanceStart,
        Action onInstanceSuccess,
        Action onInstanceFailure,
        Action onInstanceReady,
        Action<string> otherwise)
    {
        if (this == DeploymentStart) onDeploymentStart();
        else if (this == DeploymentSuccess) onDeploymentSuccess();
        else if (this == DeploymentFailure) onDeploymentFailure();
        else if (this == DeploymentStop) onDeploymentStop();
        else if (this == DeploymentRollback) onDeploymentRollback();
        else if (this == DeploymentReady) onDeploymentReady();
        else if (this == InstanceStart) onInstanceStart();
        else if (this == InstanceSuccess) onInstanceSuccess();
        else if (this == InstanceFailure) onInstanceFailure();
        else if (this == InstanceReady) onInstanceReady();
        else otherwise(Value);
    }
}
