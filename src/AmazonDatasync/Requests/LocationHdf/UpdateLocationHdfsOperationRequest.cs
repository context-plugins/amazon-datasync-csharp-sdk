using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.LocationHdf;

/// <summary>
/// The inputs of the UpdateLocationHdfs operation.
/// </summary>
public sealed record UpdateLocationHdfsOperationRequest
{
    public required XAmzTargetUpdateLocationHdfs XAmzTarget { get; init; }
}
