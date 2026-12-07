using System.Text.Json.Serialization;
using AmazonDatasync.Core.Models;

namespace AmazonDatasync.Models;

public record CreateLocationEfsResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Amazon EFS file system location that you create.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationArn")]
    public string? LocationArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
