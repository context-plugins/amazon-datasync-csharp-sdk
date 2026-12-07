using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.LocationFsxLustre;

/// <summary>
/// The inputs of the CreateLocationFsxLustre operation.
/// </summary>
public sealed record CreateLocationFsxLustreOperationRequest
{
    public required XAmzTargetAwsDataSyncLocationFsxLustreApi XAmzTarget { get; init; }
}
