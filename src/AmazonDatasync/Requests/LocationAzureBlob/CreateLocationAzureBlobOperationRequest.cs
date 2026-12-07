using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.LocationAzureBlob;

/// <summary>
/// The inputs of the CreateLocationAzureBlob operation.
/// </summary>
public sealed record CreateLocationAzureBlobOperationRequest
{
    public required XAmzTargetAwsDataSyncLocationAzureBlobApi XAmzTarget { get; init; }
}
