using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListGitHubAccountTokenNames>))]
public sealed class XAmzTargetListGitHubAccountTokenNames : OpenStringEnum<XAmzTargetListGitHubAccountTokenNames>
{
    private XAmzTargetListGitHubAccountTokenNames(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListGitHubAccountTokenNames CodeDeploy20141006ListGitHubAccountTokenNames = new(
        "CodeDeploy_20141006.ListGitHubAccountTokenNames");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006ListGitHubAccountTokenNames,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeDeploy20141006ListGitHubAccountTokenNames => onCodeDeploy20141006ListGitHubAccountTokenNames(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006ListGitHubAccountTokenNames, Action<string> otherwise)
    {
        if (this == CodeDeploy20141006ListGitHubAccountTokenNames) onCodeDeploy20141006ListGitHubAccountTokenNames();
        else otherwise(Value);
    }
}
