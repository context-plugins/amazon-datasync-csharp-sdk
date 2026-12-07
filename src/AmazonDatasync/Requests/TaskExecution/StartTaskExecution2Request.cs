using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.TaskExecution;

/// <summary>
/// The inputs of the StartTaskExecution2 operation.
/// </summary>
public sealed record StartTaskExecution2Request
{
    public required XAmzTargetStartTaskExecution XAmzTarget { get; init; }
}
