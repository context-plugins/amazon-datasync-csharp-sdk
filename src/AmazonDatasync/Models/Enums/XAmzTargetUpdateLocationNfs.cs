using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateLocationNfs>))]
public sealed class XAmzTargetUpdateLocationNfs : OpenStringEnum<XAmzTargetUpdateLocationNfs>
{
    private XAmzTargetUpdateLocationNfs(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateLocationNfs FmrsServiceUpdateLocationNfs = new(
        "FmrsService.UpdateLocationNfs");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceUpdateLocationNfs, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceUpdateLocationNfs => onFmrsServiceUpdateLocationNfs(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceUpdateLocationNfs, Action<string> otherwise)
    {
        if (this == FmrsServiceUpdateLocationNfs) onFmrsServiceUpdateLocationNfs();
        else otherwise(Value);
    }
}
