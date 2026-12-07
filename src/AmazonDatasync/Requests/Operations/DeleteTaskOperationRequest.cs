using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.Operations;

/// <summary>
/// The inputs of the DeleteTask operation.
/// </summary>
public sealed record DeleteTaskOperationRequest
{
    public required XAmzTargetDeleteTask XAmzTarget { get; init; }
}
