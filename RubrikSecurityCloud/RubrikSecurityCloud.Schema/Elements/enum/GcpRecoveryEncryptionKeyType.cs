// GcpRecoveryEncryptionKeyType.cs
//
// This generated file is part of the Rubrik PowerShell SDK.
// Manual changes to this file may be lost.

#nullable enable
using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;
using System.Runtime.Serialization;

namespace RubrikSecurityCloud.Types
{
    public enum GcpRecoveryEncryptionKeyType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "GOOGLE_MANAGED_ENCRYPTION_KEY")]
        GOOGLE_MANAGED_ENCRYPTION_KEY,

        [EnumMember(Value = "SOURCE_ENCRYPTION_KEY")]
        SOURCE_ENCRYPTION_KEY,

        [EnumMember(Value = "SPECIFIC_CUSTOMER_MANAGED_ENCRYPTION_KEY")]
        SPECIFIC_CUSTOMER_MANAGED_ENCRYPTION_KEY


    } // enum GcpRecoveryEncryptionKeyType

} // namespace RubrikSecurityCloud.Types