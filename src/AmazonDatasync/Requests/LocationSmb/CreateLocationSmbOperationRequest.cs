using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.LocationSmb;

/// <summary>
/// The inputs of the CreateLocationSmb operation.
/// </summary>
public sealed record CreateLocationSmbOperationRequest
{
    public required XAmzTargetAwsDataSyncLocationSmbApi XAmzTarget { get; init; }
}
