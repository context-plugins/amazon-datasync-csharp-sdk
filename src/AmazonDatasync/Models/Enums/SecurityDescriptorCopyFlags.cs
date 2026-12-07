using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// Specifies which components of the SMB security descriptor are copied from source to destination objects. This value is only used for transfers between SMB and Amazon FSx for Windows File Server locations or between two FSx for Windows File Server locations. For more information, see Understanding how DataSync handles file and object metadata. OWNER_DACL (default) - For each copied object, DataSync copies the following metadata: The object owner. NTFS discretionary access control lists (DACLs), which determine whether to grant access to an object. DataSync won't copy NTFS system access control
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SecurityDescriptorCopyFlags>))]
public sealed class SecurityDescriptorCopyFlags : OpenStringEnum<SecurityDescriptorCopyFlags>
{
    private SecurityDescriptorCopyFlags(string value) : base(value)
    {
    }

    public static readonly SecurityDescriptorCopyFlags None = new("NONE");

    public static readonly SecurityDescriptorCopyFlags OwnerDacl = new("OWNER_DACL");

    public static readonly SecurityDescriptorCopyFlags OwnerDaclSacl = new("OWNER_DACL_SACL");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onOwnerDacl,
        Func<TResult> onOwnerDaclSacl,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == OwnerDacl => onOwnerDacl(),
            _ when this == OwnerDaclSacl => onOwnerDaclSacl(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onOwnerDacl, Action onOwnerDaclSacl, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == OwnerDacl) onOwnerDacl();
        else if (this == OwnerDaclSacl) onOwnerDaclSacl();
        else otherwise(Value);
    }
}
