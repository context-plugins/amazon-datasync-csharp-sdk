using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.LocationFsxOpenZf;

/// <summary>
/// The inputs of the UpdateLocationFsxOpenZfs operation.
/// </summary>
public sealed record UpdateLocationFsxOpenZfsOperationRequest
{
    public required XAmzTargetUpdateLocationFsxOpenZfs XAmzTarget { get; init; }
}
