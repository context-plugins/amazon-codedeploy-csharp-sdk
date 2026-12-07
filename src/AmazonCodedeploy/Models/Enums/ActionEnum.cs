using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

/// <summary>
/// The action to take on instances in the original environment after a successful blue/green deployment. TERMINATE: Instances are terminated after a specified wait time. KEEP_ALIVE: Instances are left running after they are deregistered from the load balancer and removed from the deployment group.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionEnum>))]
public sealed class ActionEnum : OpenStringEnum<ActionEnum>
{
    private ActionEnum(string value) : base(value)
    {
    }

    public static readonly ActionEnum Terminate = new("TERMINATE");

    public static readonly ActionEnum KeepAlive = new("KEEP_ALIVE");

    public TResult Match<TResult>(Func<TResult> onTerminate,
        Func<TResult> onKeepAlive,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Terminate => onTerminate(),
            _ when this == KeepAlive => onKeepAlive(),
            _ => otherwise(Value)
        };

    public void Match(Action onTerminate, Action onKeepAlive, Action<string> otherwise)
    {
        if (this == Terminate) onTerminate();
        else if (this == KeepAlive) onKeepAlive();
        else otherwise(Value);
    }
}
