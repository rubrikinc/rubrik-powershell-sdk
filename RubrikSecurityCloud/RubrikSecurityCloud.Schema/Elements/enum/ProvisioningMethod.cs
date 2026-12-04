// ProvisioningMethod.cs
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
    public enum ProvisioningMethod
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "CLOUD_ACCOUNT_PROVISION")]
        CLOUD_ACCOUNT_PROVISION,

        [EnumMember(Value = "DIRECT_PROVISION")]
        DIRECT_PROVISION,

        [EnumMember(Value = "PROVISION_METHOD_UNSPECIFIED")]
        PROVISION_METHOD_UNSPECIFIED,

        [EnumMember(Value = "SECURE_PROVISION")]
        SECURE_PROVISION


    } // enum ProvisioningMethod

} // namespace RubrikSecurityCloud.Types