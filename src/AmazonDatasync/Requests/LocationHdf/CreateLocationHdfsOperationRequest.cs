using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.LocationHdf;

/// <summary>
/// The inputs of the CreateLocationHdfs operation.
/// </summary>
public sealed record CreateLocationHdfsOperationRequest
{
    public required XAmzTargetAwsDataSyncLocationHdfApi XAmzTarget { get; init; }
}
