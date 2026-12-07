using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.Agent;

/// <summary>
/// The inputs of the DescribeAgent operation.
/// </summary>
public sealed record DescribeAgentOperationRequest
{
    public required XAmzTargetDescribeAgent XAmzTarget { get; init; }
}
