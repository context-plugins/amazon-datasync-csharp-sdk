using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.LocationFsxOpenZf;

/// <summary>
/// The inputs of the CreateLocationFsxOpenZfs operation.
/// </summary>
public sealed record CreateLocationFsxOpenZfsOperationRequest
{
    public required XAmzTargetAwsDataSyncLocationFsxOpenZfApi XAmzTarget { get; init; }
}
