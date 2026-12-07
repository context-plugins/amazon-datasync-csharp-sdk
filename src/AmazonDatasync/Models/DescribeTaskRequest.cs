using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Models;

namespace AmazonDatasync.Models;

public record DescribeTaskRequest
{
    /// <summary>
    /// Specifies the Amazon Resource Name (ARN) of the transfer task that you want information about.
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
