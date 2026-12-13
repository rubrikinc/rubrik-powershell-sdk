// OktaPolicyType.cs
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
    public enum OktaPolicyType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "ACCESS_POLICY")]
        ACCESS_POLICY,

        [EnumMember(Value = "ENTITY_RISK_POLICY")]
        ENTITY_RISK_POLICY,

        [EnumMember(Value = "IDP_DISCOVERY_POLICY")]
        IDP_DISCOVERY_POLICY,

        [EnumMember(Value = "MFA_ENROLL_POLICY")]
        MFA_ENROLL_POLICY,

        [EnumMember(Value = "OKTA_SIGN_ON_POLICY")]
        OKTA_SIGN_ON_POLICY,

        [EnumMember(Value = "PASSWORD_POLICY")]
        PASSWORD_POLICY,

        [EnumMember(Value = "POST_AUTH_SESSION_POLICY")]
        POST_AUTH_SESSION_POLICY,

        [EnumMember(Value = "PROFILE_ENROLLMENT_POLICY")]
        PROFILE_ENROLLMENT_POLICY


    } // enum OktaPolicyType

} // namespace RubrikSecurityCloud.Types