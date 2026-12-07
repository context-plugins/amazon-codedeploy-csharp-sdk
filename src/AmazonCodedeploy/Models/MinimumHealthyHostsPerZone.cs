using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Models;
using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Models;

public record MinimumHealthyHostsPerZone
{
    /// <summary>
    /// The type associated with the MinimumHealthyHostsPerZone option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public TypeMinimumHealthyHostsPerZone? Type { get; init; }

    /// <summary>
    /// The value associated with the MinimumHealthyHostsPerZone option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("value")]
    public int? Value { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
