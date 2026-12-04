// OktaIdpType.cs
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
    public enum OktaIdpType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "IDV_VENDOR")]
        IDV_VENDOR,

        [EnumMember(Value = "OIDC_IDP")]
        OIDC_IDP,

        [EnumMember(Value = "OKTA_IDP_TYPE_UNSPECIFIED")]
        OKTA_IDP_TYPE_UNSPECIFIED,

        [EnumMember(Value = "SAML_2_0_IDP")]
        SAML_2_0_IDP,

        [EnumMember(Value = "SOCIAL_IDP")]
        SOCIAL_IDP


    } // enum OktaIdpType

} // namespace RubrikSecurityCloud.Types