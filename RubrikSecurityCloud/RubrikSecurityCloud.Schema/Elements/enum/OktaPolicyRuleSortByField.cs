// OktaPolicyRuleSortByField.cs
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
    public enum OktaPolicyRuleSortByField
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "POLICY_RULE_SORT_BY_AUTHENTICATOR_COUNT")]
        POLICY_RULE_SORT_BY_AUTHENTICATOR_COUNT,

        [EnumMember(Value = "POLICY_RULE_SORT_BY_BEHAVIOR_DETECTION_COUNT")]
        POLICY_RULE_SORT_BY_BEHAVIOR_DETECTION_COUNT,

        [EnumMember(Value = "POLICY_RULE_SORT_BY_DEVICE_ASSURANCE_POLICY_COUNT")]
        POLICY_RULE_SORT_BY_DEVICE_ASSURANCE_POLICY_COUNT,

        [EnumMember(Value = "POLICY_RULE_SORT_BY_EXCLUDED_APP_COUNT")]
        POLICY_RULE_SORT_BY_EXCLUDED_APP_COUNT,

        [EnumMember(Value = "POLICY_RULE_SORT_BY_EXCLUDED_GROUP_COUNT")]
        POLICY_RULE_SORT_BY_EXCLUDED_GROUP_COUNT,

        [EnumMember(Value = "POLICY_RULE_SORT_BY_EXCLUDED_NETWORK_ZONE_COUNT")]
        POLICY_RULE_SORT_BY_EXCLUDED_NETWORK_ZONE_COUNT,

        [EnumMember(Value = "POLICY_RULE_SORT_BY_EXCLUDED_USER_COUNT")]
        POLICY_RULE_SORT_BY_EXCLUDED_USER_COUNT,

        [EnumMember(Value = "POLICY_RULE_SORT_BY_IDENTITY_PROVIDER_COUNT")]
        POLICY_RULE_SORT_BY_IDENTITY_PROVIDER_COUNT,

        [EnumMember(Value = "POLICY_RULE_SORT_BY_INCLUDED_APP_COUNT")]
        POLICY_RULE_SORT_BY_INCLUDED_APP_COUNT,

        [EnumMember(Value = "POLICY_RULE_SORT_BY_INCLUDED_GROUP_COUNT")]
        POLICY_RULE_SORT_BY_INCLUDED_GROUP_COUNT,

        [EnumMember(Value = "POLICY_RULE_SORT_BY_INCLUDED_NETWORK_ZONE_COUNT")]
        POLICY_RULE_SORT_BY_INCLUDED_NETWORK_ZONE_COUNT,

        [EnumMember(Value = "POLICY_RULE_SORT_BY_INCLUDED_USER_COUNT")]
        POLICY_RULE_SORT_BY_INCLUDED_USER_COUNT,

        [EnumMember(Value = "POLICY_RULE_SORT_BY_LAST_UPDATED_DATE")]
        POLICY_RULE_SORT_BY_LAST_UPDATED_DATE,

        [EnumMember(Value = "POLICY_RULE_SORT_BY_NAME")]
        POLICY_RULE_SORT_BY_NAME,

        [EnumMember(Value = "POLICY_RULE_SORT_BY_PRIORITY")]
        POLICY_RULE_SORT_BY_PRIORITY,

        [EnumMember(Value = "POLICY_RULE_SORT_BY_STATUS")]
        POLICY_RULE_SORT_BY_STATUS,

        [EnumMember(Value = "POLICY_RULE_SORT_BY_UNSPECIFIED")]
        POLICY_RULE_SORT_BY_UNSPECIFIED


    } // enum OktaPolicyRuleSortByField

} // namespace RubrikSecurityCloud.Types