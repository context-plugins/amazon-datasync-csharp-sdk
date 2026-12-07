using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsDataSyncLocationSmbApi>))]
public sealed class XAmzTargetAwsDataSyncLocationSmbApi : OpenStringEnum<XAmzTargetAwsDataSyncLocationSmbApi>
{
    private XAmzTargetAwsDataSyncLocationSmbApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsDataSyncLocationSmbApi FmrsServiceCreateLocationSmb = new(
        "FmrsService.CreateLocationSmb");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceCreateLocationSmb, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceCreateLocationSmb => onFmrsServiceCreateLocationSmb(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceCreateLocationSmb, Action<string> otherwise)
    {
        if (this == FmrsServiceCreateLocationSmb) onFmrsServiceCreateLocationSmb();
        else otherwise(Value);
    }
}
