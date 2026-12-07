using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateLocationFsxWindows>))]
public sealed class XAmzTargetUpdateLocationFsxWindows : OpenStringEnum<XAmzTargetUpdateLocationFsxWindows>
{
    private XAmzTargetUpdateLocationFsxWindows(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateLocationFsxWindows FmrsServiceUpdateLocationFsxWindows = new(
        "FmrsService.UpdateLocationFsxWindows");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceUpdateLocationFsxWindows,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceUpdateLocationFsxWindows => onFmrsServiceUpdateLocationFsxWindows(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceUpdateLocationFsxWindows, Action<string> otherwise)
    {
        if (this == FmrsServiceUpdateLocationFsxWindows) onFmrsServiceUpdateLocationFsxWindows();
        else otherwise(Value);
    }
}
