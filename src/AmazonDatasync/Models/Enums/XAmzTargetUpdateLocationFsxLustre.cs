using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateLocationFsxLustre>))]
public sealed class XAmzTargetUpdateLocationFsxLustre : OpenStringEnum<XAmzTargetUpdateLocationFsxLustre>
{
    private XAmzTargetUpdateLocationFsxLustre(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateLocationFsxLustre FmrsServiceUpdateLocationFsxLustre = new(
        "FmrsService.UpdateLocationFsxLustre");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceUpdateLocationFsxLustre,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceUpdateLocationFsxLustre => onFmrsServiceUpdateLocationFsxLustre(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceUpdateLocationFsxLustre, Action<string> otherwise)
    {
        if (this == FmrsServiceUpdateLocationFsxLustre) onFmrsServiceUpdateLocationFsxLustre();
        else otherwise(Value);
    }
}
