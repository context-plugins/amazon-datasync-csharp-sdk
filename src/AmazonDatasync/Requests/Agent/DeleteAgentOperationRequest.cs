using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.Agent;

/// <summary>
/// The inputs of the DeleteAgent operation.
/// </summary>
public sealed record DeleteAgentOperationRequest
{
    public required XAmzTargetDeleteAgent XAmzTarget { get; init; }
}
