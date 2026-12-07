using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

/// <summary>
/// The status of the deployment's waiting period. READY_WAIT indicates that the deployment is ready to start shifting traffic. TERMINATION_WAIT indicates that the traffic is shifted, but the original target is not terminated.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeploymentWaitType>))]
public sealed class DeploymentWaitType : OpenStringEnum<DeploymentWaitType>
{
    private DeploymentWaitType(string value) : base(value)
    {
    }

    public static readonly DeploymentWaitType ReadyWait = new("READY_WAIT");

    public static readonly DeploymentWaitType TerminationWait = new("TERMINATION_WAIT");

    public TResult Match<TResult>(Func<TResult> onReadyWait,
        Func<TResult> onTerminationWait,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ReadyWait => onReadyWait(),
            _ when this == TerminationWait => onTerminationWait(),
            _ => otherwise(Value)
        };

    public void Match(Action onReadyWait, Action onTerminationWait, Action<string> otherwise)
    {
        if (this == ReadyWait) onReadyWait();
        else if (this == TerminationWait) onTerminationWait();
        else otherwise(Value);
    }
}
