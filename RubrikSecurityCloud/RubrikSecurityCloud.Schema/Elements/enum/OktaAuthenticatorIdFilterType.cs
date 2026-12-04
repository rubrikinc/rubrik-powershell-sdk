// OktaAuthenticatorIdFilterType.cs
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
    public enum OktaAuthenticatorIdFilterType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "OKTA_AUTHENTICATOR_ID_FILTER_TYPE_UNSPECIFIED")]
        OKTA_AUTHENTICATOR_ID_FILTER_TYPE_UNSPECIFIED,

        [EnumMember(Value = "OKTA_AUTHENTICATOR_POLICY_ID")]
        OKTA_AUTHENTICATOR_POLICY_ID,

        [EnumMember(Value = "OKTA_AUTHENTICATOR_POLICY_RULE_ID")]
        OKTA_AUTHENTICATOR_POLICY_RULE_ID


    } // enum OktaAuthenticatorIdFilterType

} // namespace RubrikSecurityCloud.Types