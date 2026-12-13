// OktaGroupPolicyIdFilterType.cs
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
    public enum OktaGroupPolicyIdFilterType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "OKTA_GROUP_POLICY_ID")]
        OKTA_GROUP_POLICY_ID,

        [EnumMember(Value = "OKTA_GROUP_POLICY_RULE_ID")]
        OKTA_GROUP_POLICY_RULE_ID


    } // enum OktaGroupPolicyIdFilterType

} // namespace RubrikSecurityCloud.Types