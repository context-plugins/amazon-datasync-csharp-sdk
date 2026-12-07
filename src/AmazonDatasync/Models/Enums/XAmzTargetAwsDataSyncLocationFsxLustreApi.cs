using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsDataSyncLocationFsxLustreApi>))]
public sealed class XAmzTargetAwsDataSyncLocationFsxLustreApi : OpenStringEnum<XAmzTargetAwsDataSyncLocationFsxLustreApi>
{
    private XAmzTargetAwsDataSyncLocationFsxLustreApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsDataSyncLocationFsxLustreApi FmrsServiceCreateLocationFsxLustre = new(
        "FmrsService.CreateLocationFsxLustre");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceCreateLocationFsxLustre,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceCreateLocationFsxLustre => onFmrsServiceCreateLocationFsxLustre(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceCreateLocationFsxLustre, Action<string> otherwise)
    {
        if (this == FmrsServiceCreateLocationFsxLustre) onFmrsServiceCreateLocationFsxLustre();
        else otherwise(Value);
    }
}
