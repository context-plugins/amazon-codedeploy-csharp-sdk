using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Models;

namespace AmazonCodedeploy.Models;

public record LambdaFunctionInfo
{
    /// <summary>
    /// The name of a Lambda function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("functionName")]
    public string? FunctionName { get; init; }

    /// <summary>
    /// The alias of a Lambda function. For more information, see Lambda Function Aliases in the Lambda Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("functionAlias")]
    public string? FunctionAlias { get; init; }

    /// <summary>
    /// The version of a Lambda function that production traffic points to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currentVersion")]
    public string? CurrentVersion { get; init; }

    /// <summary>
    /// The version of a Lambda function that production traffic points to after the Lambda function is deployed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetVersion")]
    public string? TargetVersion { get; init; }

    /// <summary>
    /// The percentage of production traffic that the target version of a Lambda function receives.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetVersionWeight")]
    public double? TargetVersionWeight { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
