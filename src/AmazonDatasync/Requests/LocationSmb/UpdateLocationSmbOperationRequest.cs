using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.LocationSmb;

/// <summary>
/// The inputs of the UpdateLocationSmb operation.
/// </summary>
public sealed record UpdateLocationSmbOperationRequest
{
    public required XAmzTargetUpdateLocationSmb XAmzTarget { get; init; }
}
