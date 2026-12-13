// OktaUserStatus.cs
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
    public enum OktaUserStatus
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "ACTIVE")]
        ACTIVE,

        [EnumMember(Value = "DEPROVISIONED")]
        DEPROVISIONED,

        [EnumMember(Value = "LOCKED_OUT")]
        LOCKED_OUT,

        [EnumMember(Value = "PASSWORD_EXPIRED")]
        PASSWORD_EXPIRED,

        [EnumMember(Value = "PROVISIONED")]
        PROVISIONED,

        [EnumMember(Value = "RECOVERY")]
        RECOVERY,

        [EnumMember(Value = "STAGED")]
        STAGED,

        [EnumMember(Value = "SUSPENDED")]
        SUSPENDED,

        [EnumMember(Value = "USER_STATUS_UNSPECIFIED")]
        USER_STATUS_UNSPECIFIED


    } // enum OktaUserStatus

} // namespace RubrikSecurityCloud.Types