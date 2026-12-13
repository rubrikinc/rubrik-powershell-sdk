// OktaProvisioningStatus.cs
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
    public enum OktaProvisioningStatus
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "OKTA_PROVISIONING_STATUS_AUTHENTICATED")]
        OKTA_PROVISIONING_STATUS_AUTHENTICATED,

        [EnumMember(Value = "OKTA_PROVISIONING_STATUS_NOT_AUTHENTICATED")]
        OKTA_PROVISIONING_STATUS_NOT_AUTHENTICATED,

        [EnumMember(Value = "OKTA_PROVISIONING_STATUS_NOT_SUPPORTED")]
        OKTA_PROVISIONING_STATUS_NOT_SUPPORTED,

        [EnumMember(Value = "OKTA_PROVISIONING_STATUS_UNSPECIFIED")]
        OKTA_PROVISIONING_STATUS_UNSPECIFIED


    } // enum OktaProvisioningStatus

} // namespace RubrikSecurityCloud.Types