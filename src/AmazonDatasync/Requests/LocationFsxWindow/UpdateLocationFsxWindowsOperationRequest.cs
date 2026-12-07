using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.LocationFsxWindow;

/// <summary>
/// The inputs of the UpdateLocationFsxWindows operation.
/// </summary>
public sealed record UpdateLocationFsxWindowsOperationRequest
{
    public required XAmzTargetUpdateLocationFsxWindows XAmzTarget { get; init; }
}
