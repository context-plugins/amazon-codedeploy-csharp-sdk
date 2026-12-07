using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

/// <summary>
/// Information about when to reroute traffic from an original environment to a replacement environment in a blue/green deployment. CONTINUE_DEPLOYMENT: Register new instances with the load balancer immediately after the new application revision is installed on the instances in the replacement environment. STOP_DEPLOYMENT: Do not register new instances with a load balancer unless traffic rerouting is started using ContinueDeployment. If traffic rerouting is not started before the end of the specified wait period, the deployment status is changed to Stopped.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionOnTimeout>))]
public sealed class ActionOnTimeout : OpenStringEnum<ActionOnTimeout>
{
    private ActionOnTimeout(string value) : base(value)
    {
    }

    public static readonly ActionOnTimeout ContinueDeployment = new("CONTINUE_DEPLOYMENT");

    public static readonly ActionOnTimeout StopDeployment = new("STOP_DEPLOYMENT");

    public TResult Match<TResult>(Func<TResult> onContinueDeployment,
        Func<TResult> onStopDeployment,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ContinueDeployment => onContinueDeployment(),
            _ when this == StopDeployment => onStopDeployment(),
            _ => otherwise(Value)
        };

    public void Match(Action onContinueDeployment, Action onStopDeployment, Action<string> otherwise)
    {
        if (this == ContinueDeployment) onContinueDeployment();
        else if (this == StopDeployment) onStopDeployment();
        else otherwise(Value);
    }
}
