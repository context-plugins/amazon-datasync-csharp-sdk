using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.TaskExecution;

/// <summary>
/// The inputs of the CancelTaskExecution operation.
/// </summary>
public sealed record CancelTaskExecutionOperationRequest
{
    public required XAmzTargetAwsDataSyncTaskExecutionApi XAmzTarget { get; init; }
}
