// OktaAuthenticatorMethodType.cs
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
    public enum OktaAuthenticatorMethodType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "AUTHENTICATOR_METHOD_CERT")]
        AUTHENTICATOR_METHOD_CERT,

        [EnumMember(Value = "AUTHENTICATOR_METHOD_DUO")]
        AUTHENTICATOR_METHOD_DUO,

        [EnumMember(Value = "AUTHENTICATOR_METHOD_EMAIL")]
        AUTHENTICATOR_METHOD_EMAIL,

        [EnumMember(Value = "AUTHENTICATOR_METHOD_IDP")]
        AUTHENTICATOR_METHOD_IDP,

        [EnumMember(Value = "AUTHENTICATOR_METHOD_NFC_PIN")]
        AUTHENTICATOR_METHOD_NFC_PIN,

        [EnumMember(Value = "AUTHENTICATOR_METHOD_OTP")]
        AUTHENTICATOR_METHOD_OTP,

        [EnumMember(Value = "AUTHENTICATOR_METHOD_PASSWORD")]
        AUTHENTICATOR_METHOD_PASSWORD,

        [EnumMember(Value = "AUTHENTICATOR_METHOD_PUSH")]
        AUTHENTICATOR_METHOD_PUSH,

        [EnumMember(Value = "AUTHENTICATOR_METHOD_SECURITY_QUESTION")]
        AUTHENTICATOR_METHOD_SECURITY_QUESTION,

        [EnumMember(Value = "AUTHENTICATOR_METHOD_SIGNED_NONCE")]
        AUTHENTICATOR_METHOD_SIGNED_NONCE,

        [EnumMember(Value = "AUTHENTICATOR_METHOD_SMS")]
        AUTHENTICATOR_METHOD_SMS,

        [EnumMember(Value = "AUTHENTICATOR_METHOD_TAC")]
        AUTHENTICATOR_METHOD_TAC,

        [EnumMember(Value = "AUTHENTICATOR_METHOD_TOTP")]
        AUTHENTICATOR_METHOD_TOTP,

        [EnumMember(Value = "AUTHENTICATOR_METHOD_UNSPECIFIED")]
        AUTHENTICATOR_METHOD_UNSPECIFIED,

        [EnumMember(Value = "AUTHENTICATOR_METHOD_VOICE")]
        AUTHENTICATOR_METHOD_VOICE,

        [EnumMember(Value = "AUTHENTICATOR_METHOD_WEBAUTHN")]
        AUTHENTICATOR_METHOD_WEBAUTHN


    } // enum OktaAuthenticatorMethodType

} // namespace RubrikSecurityCloud.Types