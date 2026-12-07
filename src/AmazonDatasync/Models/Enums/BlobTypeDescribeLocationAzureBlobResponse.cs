using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// The type of blob that you want your objects or files to be when transferring them into Azure Blob Storage. Currently, DataSync only supports moving data into Azure Blob Storage as block blobs. For more information on blob types, see the Azure Blob Storage documentation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BlobTypeDescribeLocationAzureBlobResponse>))]
public sealed class BlobTypeDescribeLocationAzureBlobResponse : OpenStringEnum<BlobTypeDescribeLocationAzureBlobResponse>
{
    private BlobTypeDescribeLocationAzureBlobResponse(string value) : base(value)
    {
    }

    public static readonly BlobTypeDescribeLocationAzureBlobResponse Block = new("BLOCK");

    public TResult Match<TResult>(Func<TResult> onBlock, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Block => onBlock(),
            _ => otherwise(Value)
        };

    public void Match(Action onBlock, Action<string> otherwise)
    {
        if (this == Block) onBlock();
        else otherwise(Value);
    }
}
