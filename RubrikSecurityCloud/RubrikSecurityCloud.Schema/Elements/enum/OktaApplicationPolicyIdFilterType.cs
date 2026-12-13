// OktaApplicationPolicyIdFilterType.cs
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
    public enum OktaApplicationPolicyIdFilterType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "OKTA_APPLICATION_POLICY_ID")]
        OKTA_APPLICATION_POLICY_ID,

        [EnumMember(Value = "OKTA_APPLICATION_POLICY_RULE_ID")]
        OKTA_APPLICATION_POLICY_RULE_ID


    } // enum OktaApplicationPolicyIdFilterType

} // namespace RubrikSecurityCloud.Types