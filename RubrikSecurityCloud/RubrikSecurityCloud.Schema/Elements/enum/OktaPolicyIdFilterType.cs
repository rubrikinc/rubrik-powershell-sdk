// OktaPolicyIdFilterType.cs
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
    public enum OktaPolicyIdFilterType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "OKTA_POLICY_APPLICATION_ID")]
        OKTA_POLICY_APPLICATION_ID,

        [EnumMember(Value = "OKTA_POLICY_AUTHENTICATOR_ID")]
        OKTA_POLICY_AUTHENTICATOR_ID,

        [EnumMember(Value = "OKTA_POLICY_BEHAVIOR_DETECTION_ID")]
        OKTA_POLICY_BEHAVIOR_DETECTION_ID,

        [EnumMember(Value = "OKTA_POLICY_DEVICE_ASSURANCE_POLICY_ID")]
        OKTA_POLICY_DEVICE_ASSURANCE_POLICY_ID,

        [EnumMember(Value = "OKTA_POLICY_GROUP_ID")]
        OKTA_POLICY_GROUP_ID,

        [EnumMember(Value = "OKTA_POLICY_NETWORK_ZONE_ID")]
        OKTA_POLICY_NETWORK_ZONE_ID,

        [EnumMember(Value = "OKTA_POLICY_USER_ID")]
        OKTA_POLICY_USER_ID


    } // enum OktaPolicyIdFilterType

} // namespace RubrikSecurityCloud.Types