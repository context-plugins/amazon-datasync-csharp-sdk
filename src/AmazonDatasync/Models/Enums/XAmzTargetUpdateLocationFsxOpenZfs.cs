using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateLocationFsxOpenZfs>))]
public sealed class XAmzTargetUpdateLocationFsxOpenZfs : OpenStringEnum<XAmzTargetUpdateLocationFsxOpenZfs>
{
    private XAmzTargetUpdateLocationFsxOpenZfs(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateLocationFsxOpenZfs FmrsServiceUpdateLocationFsxOpenZfs = new(
        "FmrsService.UpdateLocationFsxOpenZfs");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceUpdateLocationFsxOpenZfs,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceUpdateLocationFsxOpenZfs => onFmrsServiceUpdateLocationFsxOpenZfs(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceUpdateLocationFsxOpenZfs, Action<string> otherwise)
    {
        if (this == FmrsServiceUpdateLocationFsxOpenZfs) onFmrsServiceUpdateLocationFsxOpenZfs();
        else otherwise(Value);
    }
}
