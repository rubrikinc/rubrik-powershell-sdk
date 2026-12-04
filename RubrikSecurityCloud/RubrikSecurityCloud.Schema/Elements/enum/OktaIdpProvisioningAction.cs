// OktaIdpProvisioningAction.cs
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
    public enum OktaIdpProvisioningAction
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "OKTA_IDP_PROVISIONING_ACTION_AUTO")]
        OKTA_IDP_PROVISIONING_ACTION_AUTO,

        [EnumMember(Value = "OKTA_IDP_PROVISIONING_ACTION_DISABLED")]
        OKTA_IDP_PROVISIONING_ACTION_DISABLED,

        [EnumMember(Value = "OKTA_IDP_PROVISIONING_ACTION_UNSPECIFIED")]
        OKTA_IDP_PROVISIONING_ACTION_UNSPECIFIED


    } // enum OktaIdpProvisioningAction

} // namespace RubrikSecurityCloud.Types