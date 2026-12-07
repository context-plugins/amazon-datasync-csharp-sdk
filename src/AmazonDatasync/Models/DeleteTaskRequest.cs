using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Models;

namespace AmazonDatasync.Models;

public record DeleteTaskRequest
{
    /// <summary>
    /// Specifies the Amazon Resource Name (ARN) of the task that you want to delete.
    /// </summary>
    [JsonPropertyName("TaskArn")]
    public required string TaskArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
