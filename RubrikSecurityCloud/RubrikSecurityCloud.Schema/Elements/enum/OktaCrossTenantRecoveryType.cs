// OktaCrossTenantRecoveryType.cs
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
    public enum OktaCrossTenantRecoveryType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "OKTA_CROSS_TENANT_RECOVERY_TYPE_FULL_TENANT")]
        OKTA_CROSS_TENANT_RECOVERY_TYPE_FULL_TENANT,

        [EnumMember(Value = "OKTA_CROSS_TENANT_RECOVERY_TYPE_GRANULAR")]
        OKTA_CROSS_TENANT_RECOVERY_TYPE_GRANULAR,

        [EnumMember(Value = "OKTA_CROSS_TENANT_RECOVERY_TYPE_UNSPECIFIED")]
        OKTA_CROSS_TENANT_RECOVERY_TYPE_UNSPECIFIED


    } // enum OktaCrossTenantRecoveryType

} // namespace RubrikSecurityCloud.Types