// OktaAuthenticatorType.cs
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
    public enum OktaAuthenticatorType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "AUTHENTICATOR_TYPE_APP")]
        AUTHENTICATOR_TYPE_APP,

        [EnumMember(Value = "AUTHENTICATOR_TYPE_EMAIL")]
        AUTHENTICATOR_TYPE_EMAIL,

        [EnumMember(Value = "AUTHENTICATOR_TYPE_FEDERATED")]
        AUTHENTICATOR_TYPE_FEDERATED,

        [EnumMember(Value = "AUTHENTICATOR_TYPE_PASSWORD")]
        AUTHENTICATOR_TYPE_PASSWORD,

        [EnumMember(Value = "AUTHENTICATOR_TYPE_PHONE")]
        AUTHENTICATOR_TYPE_PHONE,

        [EnumMember(Value = "AUTHENTICATOR_TYPE_PROXIMITY")]
        AUTHENTICATOR_TYPE_PROXIMITY,

        [EnumMember(Value = "AUTHENTICATOR_TYPE_SECURITY_KEY")]
        AUTHENTICATOR_TYPE_SECURITY_KEY,

        [EnumMember(Value = "AUTHENTICATOR_TYPE_SECURITY_QUESTION")]
        AUTHENTICATOR_TYPE_SECURITY_QUESTION,

        [EnumMember(Value = "AUTHENTICATOR_TYPE_TAC")]
        AUTHENTICATOR_TYPE_TAC,

        [EnumMember(Value = "AUTHENTICATOR_TYPE_UNSPECIFIED")]
        AUTHENTICATOR_TYPE_UNSPECIFIED


    } // enum OktaAuthenticatorType

} // namespace RubrikSecurityCloud.Types