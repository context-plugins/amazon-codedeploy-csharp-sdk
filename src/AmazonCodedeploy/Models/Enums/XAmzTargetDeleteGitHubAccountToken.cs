using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteGitHubAccountToken>))]
public sealed class XAmzTargetDeleteGitHubAccountToken : OpenStringEnum<XAmzTargetDeleteGitHubAccountToken>
{
    private XAmzTargetDeleteGitHubAccountToken(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteGitHubAccountToken CodeDeploy20141006DeleteGitHubAccountToken = new(
        "CodeDeploy_20141006.DeleteGitHubAccountToken");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006DeleteGitHubAccountToken,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeDeploy20141006DeleteGitHubAccountToken => onCodeDeploy20141006DeleteGitHubAccountToken(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006DeleteGitHubAccountToken, Action<string> otherwise)
    {
        if (this == CodeDeploy20141006DeleteGitHubAccountToken) onCodeDeploy20141006DeleteGitHubAccountToken();
        else otherwise(Value);
    }
}
