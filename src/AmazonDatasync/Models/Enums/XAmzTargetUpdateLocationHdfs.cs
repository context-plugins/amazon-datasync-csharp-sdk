using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateLocationHdfs>))]
public sealed class XAmzTargetUpdateLocationHdfs : OpenStringEnum<XAmzTargetUpdateLocationHdfs>
{
    private XAmzTargetUpdateLocationHdfs(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateLocationHdfs FmrsServiceUpdateLocationHdfs = new(
        "FmrsService.UpdateLocationHdfs");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceUpdateLocationHdfs, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceUpdateLocationHdfs => onFmrsServiceUpdateLocationHdfs(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceUpdateLocationHdfs, Action<string> otherwise)
    {
        if (this == FmrsServiceUpdateLocationHdfs) onFmrsServiceUpdateLocationHdfs();
        else otherwise(Value);
    }
}
