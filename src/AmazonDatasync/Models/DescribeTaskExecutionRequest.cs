using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Models;

namespace AmazonDatasync.Models;

public record DescribeTaskExecutionRequest
{
    /// <summary>
    /// Specifies the Amazon Resource Name (ARN) of the task execution that you want information about.
    /// </summary>
    [JsonPropertyName("TaskExecutionArn")]
    public required string TaskExecutionArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
