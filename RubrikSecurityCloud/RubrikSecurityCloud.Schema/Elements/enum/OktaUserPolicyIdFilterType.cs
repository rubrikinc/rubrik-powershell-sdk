// OktaUserPolicyIdFilterType.cs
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
    public enum OktaUserPolicyIdFilterType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "OKTA_USER_POLICY_ID")]
        OKTA_USER_POLICY_ID,

        [EnumMember(Value = "OKTA_USER_POLICY_RULE_ID")]
        OKTA_USER_POLICY_RULE_ID


    } // enum OktaUserPolicyIdFilterType

} // namespace RubrikSecurityCloud.Types