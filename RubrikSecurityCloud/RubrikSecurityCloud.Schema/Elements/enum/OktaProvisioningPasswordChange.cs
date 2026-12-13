// OktaProvisioningPasswordChange.cs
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
    public enum OktaProvisioningPasswordChange
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "OKTA_PROVISIONING_PASSWORD_CHANGE_CHANGE")]
        OKTA_PROVISIONING_PASSWORD_CHANGE_CHANGE,

        [EnumMember(Value = "OKTA_PROVISIONING_PASSWORD_CHANGE_KEEP_EXISTING")]
        OKTA_PROVISIONING_PASSWORD_CHANGE_KEEP_EXISTING,

        [EnumMember(Value = "OKTA_PROVISIONING_PASSWORD_CHANGE_UNSPECIFIED")]
        OKTA_PROVISIONING_PASSWORD_CHANGE_UNSPECIFIED


    } // enum OktaProvisioningPasswordChange

} // namespace RubrikSecurityCloud.Types