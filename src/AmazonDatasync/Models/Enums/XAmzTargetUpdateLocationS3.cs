using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateLocationS3>))]
public sealed class XAmzTargetUpdateLocationS3 : OpenStringEnum<XAmzTargetUpdateLocationS3>
{
    private XAmzTargetUpdateLocationS3(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateLocationS3 FmrsServiceUpdateLocationS3 = new("FmrsService.UpdateLocationS3");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceUpdateLocationS3, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceUpdateLocationS3 => onFmrsServiceUpdateLocationS3(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceUpdateLocationS3, Action<string> otherwise)
    {
        if (this == FmrsServiceUpdateLocationS3) onFmrsServiceUpdateLocationS3();
        else otherwise(Value);
    }
}
