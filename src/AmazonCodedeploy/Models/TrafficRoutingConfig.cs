using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Models;
using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Models;

public record TrafficRoutingConfig
{
    /// <summary>
    /// The type of traffic shifting (TimeBasedCanary or TimeBasedLinear) used by a deployment configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public TypeTrafficRoutingConfig? Type { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeBasedCanary")]
    public TimeBasedCanary? TimeBasedCanary { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeBasedLinear")]
    public TimeBasedLinear? TimeBasedLinear { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
