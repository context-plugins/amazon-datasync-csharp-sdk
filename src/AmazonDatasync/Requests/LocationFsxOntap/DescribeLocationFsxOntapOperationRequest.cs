using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.LocationFsxOntap;

/// <summary>
/// The inputs of the DescribeLocationFsxOntap operation.
/// </summary>
public sealed record DescribeLocationFsxOntapOperationRequest
{
    public required XAmzTargetDescribeLocationFsxOntap XAmzTarget { get; init; }
}
