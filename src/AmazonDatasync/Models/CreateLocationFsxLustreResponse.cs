using System.Text.Json.Serialization;
using AmazonDatasync.Core.Models;

namespace AmazonDatasync.Models;

public record CreateLocationFsxLustreResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the FSx for Lustre file system location that you created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationArn")]
    public string? LocationArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
