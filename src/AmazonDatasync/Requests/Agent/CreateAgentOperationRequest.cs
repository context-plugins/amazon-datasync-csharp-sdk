using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.Agent;

/// <summary>
/// The inputs of the CreateAgent operation.
/// </summary>
public sealed record CreateAgentOperationRequest
{
    public required XAmzTarget XAmzTarget { get; init; }
}
