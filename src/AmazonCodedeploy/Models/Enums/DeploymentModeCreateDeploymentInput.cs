using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

/// <summary>
/// The type of deployment to create. Valid values are: STANDARD: Deploys the specified revision. This is the default behavior if deploymentMode is not specified. RESTART: Restarts the application on the target instances using the revision from the deployment group's last successful deployment, without downloading a new revision. RESTART is supported only for EC2/On-premises in-place deployments. When deploymentMode is RESTART, the following apply: The call is rejected for Amazon ECS and Lambda deployments. The revision parameter (including its s3Location and gitHubLocation) must not be specified,
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeploymentModeCreateDeploymentInput>))]
public sealed class DeploymentModeCreateDeploymentInput : OpenStringEnum<DeploymentModeCreateDeploymentInput>
{
    private DeploymentModeCreateDeploymentInput(string value) : base(value)
    {
    }

    public static readonly DeploymentModeCreateDeploymentInput Standard = new("STANDARD");

    public static readonly DeploymentModeCreateDeploymentInput Restart = new("RESTART");

    public TResult Match<TResult>(Func<TResult> onStandard, Func<TResult> onRestart, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Standard => onStandard(),
            _ when this == Restart => onRestart(),
            _ => otherwise(Value)
        };

    public void Match(Action onStandard, Action onRestart, Action<string> otherwise)
    {
        if (this == Standard) onStandard();
        else if (this == Restart) onRestart();
        else otherwise(Value);
    }
}
