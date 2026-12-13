// OktaProvisioningToggleStatus.cs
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
    public enum OktaProvisioningToggleStatus
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "OKTA_PROVISIONING_TOGGLE_DISABLED")]
        OKTA_PROVISIONING_TOGGLE_DISABLED,

        [EnumMember(Value = "OKTA_PROVISIONING_TOGGLE_ENABLED")]
        OKTA_PROVISIONING_TOGGLE_ENABLED,

        [EnumMember(Value = "OKTA_PROVISIONING_TOGGLE_STATUS_UNSPECIFIED")]
        OKTA_PROVISIONING_TOGGLE_STATUS_UNSPECIFIED


    } // enum OktaProvisioningToggleStatus

} // namespace RubrikSecurityCloud.Types