using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.AmazonDatasyncRestApi;

/// <summary>
/// The inputs of the CreateTask operation.
/// </summary>
public sealed record CreateTaskOperationRequest
{
    public required XAmzTargetCreateTask XAmzTarget { get; init; }
}
