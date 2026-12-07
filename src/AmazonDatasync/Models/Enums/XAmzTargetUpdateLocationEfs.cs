using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateLocationEfs>))]
public sealed class XAmzTargetUpdateLocationEfs : OpenStringEnum<XAmzTargetUpdateLocationEfs>
{
    private XAmzTargetUpdateLocationEfs(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateLocationEfs FmrsServiceUpdateLocationEfs = new(
        "FmrsService.UpdateLocationEfs");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceUpdateLocationEfs, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceUpdateLocationEfs => onFmrsServiceUpdateLocationEfs(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceUpdateLocationEfs, Action<string> otherwise)
    {
        if (this == FmrsServiceUpdateLocationEfs) onFmrsServiceUpdateLocationEfs();
        else otherwise(Value);
    }
}
