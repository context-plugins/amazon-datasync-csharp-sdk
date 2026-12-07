using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateLocationS3>))]
public sealed class XAmzTargetCreateLocationS3 : OpenStringEnum<XAmzTargetCreateLocationS3>
{
    private XAmzTargetCreateLocationS3(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateLocationS3 FmrsServiceCreateLocationS3 = new("FmrsService.CreateLocationS3");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceCreateLocationS3, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceCreateLocationS3 => onFmrsServiceCreateLocationS3(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceCreateLocationS3, Action<string> otherwise)
    {
        if (this == FmrsServiceCreateLocationS3) onFmrsServiceCreateLocationS3();
        else otherwise(Value);
    }
}
