using System.Text.Json.Serialization;
using AmazonDatasync.Core.Models;
using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Models;

public record TaskExecutionListEntry
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of a task execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TaskExecutionArn")]
    public string? TaskExecutionArn { get; init; }

    /// <summary>
    /// The status of a task execution. For more information, see Task execution statuses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusTaskExecutionListEntry? Status { get; init; }

    /// <summary>
    /// The task mode that you're using. For more information, see Choosing a task mode for your data transfer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TaskMode")]
    public TaskModeVariantXvirzk? TaskMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
