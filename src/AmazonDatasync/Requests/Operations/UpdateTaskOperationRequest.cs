using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.Operations;

/// <summary>
/// The inputs of the UpdateTask operation.
/// </summary>
public sealed record UpdateTaskOperationRequest
{
    public required XAmzTargetUpdateTask XAmzTarget { get; init; }
}
