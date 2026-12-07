using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.Agent;

/// <summary>
/// The inputs of the UpdateAgent operation.
/// </summary>
public sealed record UpdateAgentOperationRequest
{
    public required XAmzTargetUpdateAgent XAmzTarget { get; init; }
}
