using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.TaskExecution;

/// <summary>
/// The inputs of the UpdateTaskExecution operation.
/// </summary>
public sealed record UpdateTaskExecutionOperationRequest
{
    public required XAmzTargetUpdateTaskExecution XAmzTarget { get; init; }
}
