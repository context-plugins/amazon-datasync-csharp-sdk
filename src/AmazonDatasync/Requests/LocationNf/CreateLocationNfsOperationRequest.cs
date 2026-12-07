using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.LocationNf;

/// <summary>
/// The inputs of the CreateLocationNfs operation.
/// </summary>
public sealed record CreateLocationNfsOperationRequest
{
    public required XAmzTargetAwsDataSyncLocationNfApi XAmzTarget { get; init; }
}
