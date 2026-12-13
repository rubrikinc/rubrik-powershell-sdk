// OktaApplicationSignOnMode.cs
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
    public enum OktaApplicationSignOnMode
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "AUTO_LOGIN")]
        AUTO_LOGIN,

        [EnumMember(Value = "BASIC_AUTH")]
        BASIC_AUTH,

        [EnumMember(Value = "BOOKMARK")]
        BOOKMARK,

        [EnumMember(Value = "BROWSER_PLUGIN")]
        BROWSER_PLUGIN,

        [EnumMember(Value = "OPENID_CONNECT")]
        OPENID_CONNECT,

        [EnumMember(Value = "SAML_1_1")]
        SAML_1_1,

        [EnumMember(Value = "SAML_2_0")]
        SAML_2_0,

        [EnumMember(Value = "SECURE_PASSWORD_STORE")]
        SECURE_PASSWORD_STORE,

        [EnumMember(Value = "SIGN_ON_MODE_UNSPECIFIED")]
        SIGN_ON_MODE_UNSPECIFIED,

        [EnumMember(Value = "WS_FEDERATION")]
        WS_FEDERATION


    } // enum OktaApplicationSignOnMode

} // namespace RubrikSecurityCloud.Types