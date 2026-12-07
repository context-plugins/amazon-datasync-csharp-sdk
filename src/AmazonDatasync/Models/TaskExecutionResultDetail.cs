using System.Text.Json.Serialization;
using AmazonDatasync.Core.Models;
using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Models;

public record TaskExecutionResultDetail
{
    /// <summary>
    /// The time in milliseconds that your task execution was in the PREPARING step. For more information, see Task execution statuses. For Enhanced mode tasks, the value is always 0. For more information, see How DataSync prepares your data transfer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrepareDuration")]
    public int? PrepareDuration { get; init; }

    /// <summary>
    /// The status of the PREPARING step for your task execution. For more information, see Task execution statuses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrepareStatus")]
    public PrepareStatus? PrepareStatus { get; init; }

    /// <summary>
    /// The time in milliseconds that your task execution ran.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalDuration")]
    public int? TotalDuration { get; init; }

    /// <summary>
    /// The time in milliseconds that your task execution was in the TRANSFERRING step. For more information, see Task execution statuses. For Enhanced mode tasks, the value is always 0. For more information, see How DataSync transfers your data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransferDuration")]
    public int? TransferDuration { get; init; }

    /// <summary>
    /// The status of the TRANSFERRING step for your task execution. For more information, see Task execution statuses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransferStatus")]
    public TransferStatus? TransferStatus { get; init; }

    /// <summary>
    /// The time in milliseconds that your task execution was in the VERIFYING step. For more information, see Task execution statuses. For Enhanced mode tasks, the value is always 0. For more information, see How DataSync verifies your data's integrity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VerifyDuration")]
    public int? VerifyDuration { get; init; }

    /// <summary>
    /// The status of the VERIFYING step for your task execution. For more information, see Task execution statuses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VerifyStatus")]
    public VerifyStatus? VerifyStatus { get; init; }

    /// <summary>
    /// An error that DataSync encountered during your task execution. You can use this information to help troubleshoot issues.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ErrorCode")]
    public string? ErrorCode { get; init; }

    /// <summary>
    /// The detailed description of an error that DataSync encountered during your task execution. You can use this information to help troubleshoot issues.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ErrorDetail")]
    public string? ErrorDetail { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
