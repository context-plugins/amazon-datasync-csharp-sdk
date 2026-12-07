using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsDataSyncLocationFsxOntapApi>))]
public sealed class XAmzTargetAwsDataSyncLocationFsxOntapApi : OpenStringEnum<XAmzTargetAwsDataSyncLocationFsxOntapApi>
{
    private XAmzTargetAwsDataSyncLocationFsxOntapApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsDataSyncLocationFsxOntapApi FmrsServiceCreateLocationFsxOntap = new(
        "FmrsService.CreateLocationFsxOntap");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceCreateLocationFsxOntap, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceCreateLocationFsxOntap => onFmrsServiceCreateLocationFsxOntap(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceCreateLocationFsxOntap, Action<string> otherwise)
    {
        if (this == FmrsServiceCreateLocationFsxOntap) onFmrsServiceCreateLocationFsxOntap();
        else otherwise(Value);
    }
}
