// OktaAuthServerPolicyRuleStatus.cs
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
    public enum OktaAuthServerPolicyRuleStatus
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "AUTH_SERVER_POLICY_RULE_STATUS_ACTIVE")]
        AUTH_SERVER_POLICY_RULE_STATUS_ACTIVE,

        [EnumMember(Value = "AUTH_SERVER_POLICY_RULE_STATUS_INACTIVE")]
        AUTH_SERVER_POLICY_RULE_STATUS_INACTIVE,

        [EnumMember(Value = "AUTH_SERVER_POLICY_RULE_STATUS_UNSPECIFIED")]
        AUTH_SERVER_POLICY_RULE_STATUS_UNSPECIFIED


    } // enum OktaAuthServerPolicyRuleStatus

} // namespace RubrikSecurityCloud.Types