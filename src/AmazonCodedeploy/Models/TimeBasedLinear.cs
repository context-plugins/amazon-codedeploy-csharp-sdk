using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Models;

namespace AmazonCodedeploy.Models;

public record TimeBasedLinear
{
    /// <summary>
    /// The percentage of traffic that is shifted at the start of each increment of a TimeBasedLinear deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("linearPercentage")]
    public int? LinearPercentage { get; init; }

    /// <summary>
    /// The number of minutes between each incremental traffic shift of a TimeBasedLinear deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("linearInterval")]
    public int? LinearInterval { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
