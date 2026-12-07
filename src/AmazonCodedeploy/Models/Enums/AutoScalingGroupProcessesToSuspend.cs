using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AutoScalingGroupProcessesToSuspend>))]
public sealed class AutoScalingGroupProcessesToSuspend : OpenStringEnum<AutoScalingGroupProcessesToSuspend>
{
    private AutoScalingGroupProcessesToSuspend(string value) : base(value)
    {
    }

    public static readonly AutoScalingGroupProcessesToSuspend Terminate = new("Terminate");

    public static readonly AutoScalingGroupProcessesToSuspend AzRebalance = new("AZRebalance");

    public static readonly AutoScalingGroupProcessesToSuspend InstanceRefresh = new("InstanceRefresh");

    public static readonly AutoScalingGroupProcessesToSuspend ScheduledActions = new("ScheduledActions");

    public TResult Match<TResult>(Func<TResult> onTerminate,
        Func<TResult> onAzRebalance,
        Func<TResult> onInstanceRefresh,
        Func<TResult> onScheduledActions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Terminate => onTerminate(),
            _ when this == AzRebalance => onAzRebalance(),
            _ when this == InstanceRefresh => onInstanceRefresh(),
            _ when this == ScheduledActions => onScheduledActions(),
            _ => otherwise(Value)
        };

    public void Match(Action onTerminate,
        Action onAzRebalance,
        Action onInstanceRefresh,
        Action onScheduledActions,
        Action<string> otherwise)
    {
        if (this == Terminate) onTerminate();
        else if (this == AzRebalance) onAzRebalance();
        else if (this == InstanceRefresh) onInstanceRefresh();
        else if (this == ScheduledActions) onScheduledActions();
        else otherwise(Value);
    }
}
