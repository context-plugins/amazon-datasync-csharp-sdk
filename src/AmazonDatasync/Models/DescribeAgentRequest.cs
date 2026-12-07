using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Models;

namespace AmazonDatasync.Models;

public record DescribeAgentRequest
{
    /// <summary>
    /// Specifies the Amazon Resource Name (ARN) of the DataSync agent that you want information about.
    /// </summary>
    [JsonPropertyName("AgentArn")]
    public required string AgentArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
