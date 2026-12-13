// OktaPolicyRuleStatus.cs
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
    public enum OktaPolicyRuleStatus
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "POLICY_RULE_STATUS_ACTIVE")]
        POLICY_RULE_STATUS_ACTIVE,

        [EnumMember(Value = "POLICY_RULE_STATUS_INACTIVE")]
        POLICY_RULE_STATUS_INACTIVE,

        [EnumMember(Value = "POLICY_RULE_STATUS_UNSPECIFIED")]
        POLICY_RULE_STATUS_UNSPECIFIED


    } // enum OktaPolicyRuleStatus

} // namespace RubrikSecurityCloud.Types