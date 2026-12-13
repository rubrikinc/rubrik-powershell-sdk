// OktaAuthServerGrantType.cs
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
    public enum OktaAuthServerGrantType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "AUTH_SERVER_GRANT_TYPE_AUTHORIZATION_CODE")]
        AUTH_SERVER_GRANT_TYPE_AUTHORIZATION_CODE,

        [EnumMember(Value = "AUTH_SERVER_GRANT_TYPE_CIBA")]
        AUTH_SERVER_GRANT_TYPE_CIBA,

        [EnumMember(Value = "AUTH_SERVER_GRANT_TYPE_CLIENT_CREDENTIALS")]
        AUTH_SERVER_GRANT_TYPE_CLIENT_CREDENTIALS,

        [EnumMember(Value = "AUTH_SERVER_GRANT_TYPE_DEVICE_CODE")]
        AUTH_SERVER_GRANT_TYPE_DEVICE_CODE,

        [EnumMember(Value = "AUTH_SERVER_GRANT_TYPE_IMPLICIT")]
        AUTH_SERVER_GRANT_TYPE_IMPLICIT,

        [EnumMember(Value = "AUTH_SERVER_GRANT_TYPE_MFA_OOB")]
        AUTH_SERVER_GRANT_TYPE_MFA_OOB,

        [EnumMember(Value = "AUTH_SERVER_GRANT_TYPE_MFA_OTP")]
        AUTH_SERVER_GRANT_TYPE_MFA_OTP,

        [EnumMember(Value = "AUTH_SERVER_GRANT_TYPE_OOB")]
        AUTH_SERVER_GRANT_TYPE_OOB,

        [EnumMember(Value = "AUTH_SERVER_GRANT_TYPE_OTP")]
        AUTH_SERVER_GRANT_TYPE_OTP,

        [EnumMember(Value = "AUTH_SERVER_GRANT_TYPE_PASSWORD")]
        AUTH_SERVER_GRANT_TYPE_PASSWORD,

        [EnumMember(Value = "AUTH_SERVER_GRANT_TYPE_SAML2_BEARER")]
        AUTH_SERVER_GRANT_TYPE_SAML2_BEARER,

        [EnumMember(Value = "AUTH_SERVER_GRANT_TYPE_TOKEN_EXCHANGE")]
        AUTH_SERVER_GRANT_TYPE_TOKEN_EXCHANGE,

        [EnumMember(Value = "AUTH_SERVER_GRANT_TYPE_UNSPECIFIED")]
        AUTH_SERVER_GRANT_TYPE_UNSPECIFIED


    } // enum OktaAuthServerGrantType

} // namespace RubrikSecurityCloud.Types