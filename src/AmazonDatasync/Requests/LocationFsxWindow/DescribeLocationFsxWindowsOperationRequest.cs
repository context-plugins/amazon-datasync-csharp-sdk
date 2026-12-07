using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.LocationFsxWindow;

/// <summary>
/// The inputs of the DescribeLocationFsxWindows operation.
/// </summary>
public sealed record DescribeLocationFsxWindowsOperationRequest
{
    public required XAmzTargetDescribeLocationFsxWindows XAmzTarget { get; init; }
}
