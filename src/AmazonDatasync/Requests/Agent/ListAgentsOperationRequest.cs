using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.Agent;

/// <summary>
/// The inputs of the ListAgents operation.
/// </summary>
public sealed record ListAgentsOperationRequest
{
    public required XAmzTargetListAgents XAmzTarget { get; init; }
}
