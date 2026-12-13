// EntraIdConsentPolicyScope.cs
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
    public enum EntraIdConsentPolicyScope
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "ENTRA_ID_CONSENT_POLICY_SCOPE_CHAT")]
        ENTRA_ID_CONSENT_POLICY_SCOPE_CHAT,

        [EnumMember(Value = "ENTRA_ID_CONSENT_POLICY_SCOPE_TEAM")]
        ENTRA_ID_CONSENT_POLICY_SCOPE_TEAM,

        [EnumMember(Value = "ENTRA_ID_CONSENT_POLICY_SCOPE_TENANT")]
        ENTRA_ID_CONSENT_POLICY_SCOPE_TENANT,

        [EnumMember(Value = "ENTRA_ID_CONSENT_POLICY_SCOPE_UNSPECIFIED")]
        ENTRA_ID_CONSENT_POLICY_SCOPE_UNSPECIFIED


    } // enum EntraIdConsentPolicyScope

} // namespace RubrikSecurityCloud.Types