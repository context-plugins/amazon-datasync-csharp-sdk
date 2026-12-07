using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.LocationFsxLustre;

/// <summary>
/// The inputs of the UpdateLocationFsxLustre operation.
/// </summary>
public sealed record UpdateLocationFsxLustreOperationRequest
{
    public required XAmzTargetUpdateLocationFsxLustre XAmzTarget { get; init; }
}
