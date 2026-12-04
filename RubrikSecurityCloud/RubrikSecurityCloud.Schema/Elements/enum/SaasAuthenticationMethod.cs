// SaasAuthenticationMethod.cs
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
    public enum SaasAuthenticationMethod
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "JWT_BEARER")]
        JWT_BEARER,

        [EnumMember(Value = "OAUTH_WEB_LOGIN")]
        OAUTH_WEB_LOGIN


    } // enum SaasAuthenticationMethod

} // namespace RubrikSecurityCloud.Types