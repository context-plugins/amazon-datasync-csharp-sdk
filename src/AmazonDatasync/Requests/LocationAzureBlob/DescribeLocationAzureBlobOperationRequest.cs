using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.LocationAzureBlob;

/// <summary>
/// The inputs of the DescribeLocationAzureBlob operation.
/// </summary>
public sealed record DescribeLocationAzureBlobOperationRequest
{
    public required XAmzTargetDescribeLocationAzureBlob XAmzTarget { get; init; }
}
