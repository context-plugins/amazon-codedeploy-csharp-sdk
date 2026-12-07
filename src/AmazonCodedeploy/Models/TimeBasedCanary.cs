using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Models;

namespace AmazonCodedeploy.Models;

public record TimeBasedCanary
{
    /// <summary>
    /// The percentage of traffic to shift in the first increment of a TimeBasedCanary deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("canaryPercentage")]
    public int? CanaryPercentage { get; init; }

    /// <summary>
    /// The number of minutes between the first and second traffic shifts of a TimeBasedCanary deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("canaryInterval")]
    public int? CanaryInterval { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
