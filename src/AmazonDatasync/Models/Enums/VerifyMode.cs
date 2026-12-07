using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// Specifies if and how DataSync checks the integrity of your data at the end of your transfer. ONLY_FILES_TRANSFERRED (recommended) - DataSync calculates the checksum of transferred data (including metadata) at the source location. At the end of the transfer, DataSync then compares this checksum to the checksum calculated on that data at the destination. This is the default option for Enhanced mode tasks. We recommend this option when transferring to S3 Glacier Flexible Retrieval or S3 Glacier Deep Archive storage classes. For more information, see Storage class considerations with Amazon S3 loc
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VerifyMode>))]
public sealed class VerifyMode : OpenStringEnum<VerifyMode>
{
    private VerifyMode(string value) : base(value)
    {
    }

    public static readonly VerifyMode PointInTimeConsistent = new("POINT_IN_TIME_CONSISTENT");

    public static readonly VerifyMode OnlyFilesTransferred = new("ONLY_FILES_TRANSFERRED");

    public static readonly VerifyMode None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onPointInTimeConsistent,
        Func<TResult> onOnlyFilesTransferred,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PointInTimeConsistent => onPointInTimeConsistent(),
            _ when this == OnlyFilesTransferred => onOnlyFilesTransferred(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onPointInTimeConsistent,
        Action onOnlyFilesTransferred,
        Action onNone,
        Action<string> otherwise)
    {
        if (this == PointInTimeConsistent) onPointInTimeConsistent();
        else if (this == OnlyFilesTransferred) onOnlyFilesTransferred();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
