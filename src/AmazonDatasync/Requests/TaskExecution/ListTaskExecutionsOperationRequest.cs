using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.TaskExecution;

/// <summary>
/// The inputs of the ListTaskExecutions operation.
/// </summary>
public sealed record ListTaskExecutionsOperationRequest
{
    public required XAmzTargetListTaskExecutions XAmzTarget { get; init; }
}
