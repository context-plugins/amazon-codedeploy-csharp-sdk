using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

/// <summary>
/// Information about how CodeDeploy handles files that already exist in a deployment target location but weren't part of the previous successful deployment. The fileExistsBehavior parameter takes any of the following values: DISALLOW: The deployment fails. This is also the default behavior if no option is specified. OVERWRITE: The version of the file from the application revision currently being deployed replaces the version already on the instance. RETAIN: The version of the file already on the instance is kept and used as part of the new deployment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FileExistsBehaviorCreateDeploymentInput>))]
public sealed class FileExistsBehaviorCreateDeploymentInput : OpenStringEnum<FileExistsBehaviorCreateDeploymentInput>
{
    private FileExistsBehaviorCreateDeploymentInput(string value) : base(value)
    {
    }

    public static readonly FileExistsBehaviorCreateDeploymentInput Disallow = new("DISALLOW");

    public static readonly FileExistsBehaviorCreateDeploymentInput Overwrite = new("OVERWRITE");

    public static readonly FileExistsBehaviorCreateDeploymentInput Retain = new("RETAIN");

    public TResult Match<TResult>(Func<TResult> onDisallow,
        Func<TResult> onOverwrite,
        Func<TResult> onRetain,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Disallow => onDisallow(),
            _ when this == Overwrite => onOverwrite(),
            _ when this == Retain => onRetain(),
            _ => otherwise(Value)
        };

    public void Match(Action onDisallow, Action onOverwrite, Action onRetain, Action<string> otherwise)
    {
        if (this == Disallow) onDisallow();
        else if (this == Overwrite) onOverwrite();
        else if (this == Retain) onRetain();
        else otherwise(Value);
    }
}
