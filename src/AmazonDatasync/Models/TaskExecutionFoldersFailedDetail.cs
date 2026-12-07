using System.Text.Json.Serialization;
using AmazonDatasync.Core.Models;

namespace AmazonDatasync.Models;

public record TaskExecutionFoldersFailedDetail
{
    /// <summary>
    /// The number of directories that DataSync fails to list during your task execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("List")]
    public int? List { get; init; }

    /// <summary>
    /// The number of directories that DataSync fails to prepare during your task execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Prepare")]
    public int? Prepare { get; init; }

    /// <summary>
    /// The number of directories that DataSync fails to transfer during your task execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Transfer")]
    public int? Transfer { get; init; }

    /// <summary>
    /// The number of directories that DataSync fails to verify during your task execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Verify")]
    public int? Verify { get; init; }

    /// <summary>
    /// The number of directories that DataSync fails to delete during your task execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Delete")]
    public int? Delete { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
