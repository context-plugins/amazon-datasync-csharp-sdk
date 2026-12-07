using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Models;

namespace AmazonDatasync.Models;

public record UpdateAgentRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the agent to update.
    /// </summary>
    [JsonPropertyName("AgentArn")]
    public required string AgentArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name that you want to use to configure the agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
