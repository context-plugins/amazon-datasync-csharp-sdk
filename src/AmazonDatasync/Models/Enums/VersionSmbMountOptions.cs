using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// By default, DataSync automatically chooses an SMB protocol version based on negotiation with your SMB file server. You also can configure DataSync to use a specific SMB version, but we recommend doing this only if DataSync has trouble negotiating with the SMB file server automatically. These are the following options for configuring the SMB version: AUTOMATIC (default): DataSync and the SMB file server negotiate the highest version of SMB that they mutually support between 2.1 and 3.1.1. This is the recommended option. If you instead choose a specific version that your file server doesn't supp
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VersionSmbMountOptions>))]
public sealed class VersionSmbMountOptions : OpenStringEnum<VersionSmbMountOptions>
{
    private VersionSmbMountOptions(string value) : base(value)
    {
    }

    public static readonly VersionSmbMountOptions Automatic = new("AUTOMATIC");

    public static readonly VersionSmbMountOptions Smb2 = new("SMB2");

    public static readonly VersionSmbMountOptions Smb3 = new("SMB3");

    public static readonly VersionSmbMountOptions Smb1 = new("SMB1");

    public static readonly VersionSmbMountOptions Smb20 = new("SMB2_0");

    public TResult Match<TResult>(Func<TResult> onAutomatic,
        Func<TResult> onSmb2,
        Func<TResult> onSmb3,
        Func<TResult> onSmb1,
        Func<TResult> onSmb20,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Automatic => onAutomatic(),
            _ when this == Smb2 => onSmb2(),
            _ when this == Smb3 => onSmb3(),
            _ when this == Smb1 => onSmb1(),
            _ when this == Smb20 => onSmb20(),
            _ => otherwise(Value)
        };

    public void Match(Action onAutomatic,
        Action onSmb2,
        Action onSmb3,
        Action onSmb1,
        Action onSmb20,
        Action<string> otherwise)
    {
        if (this == Automatic) onAutomatic();
        else if (this == Smb2) onSmb2();
        else if (this == Smb3) onSmb3();
        else if (this == Smb1) onSmb1();
        else if (this == Smb20) onSmb20();
        else otherwise(Value);
    }
}
