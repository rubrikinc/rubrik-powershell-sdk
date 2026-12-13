// OktaHookAuthentication.cs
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
    public enum OktaHookAuthentication
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "HOOK_AUTHENTICATION_HTTP_HEADERS")]
        HOOK_AUTHENTICATION_HTTP_HEADERS,

        [EnumMember(Value = "HOOK_AUTHENTICATION_OAUTH2")]
        HOOK_AUTHENTICATION_OAUTH2,

        [EnumMember(Value = "HOOK_AUTHENTICATION_UNAUTHENTICATED")]
        HOOK_AUTHENTICATION_UNAUTHENTICATED,

        [EnumMember(Value = "HOOK_AUTHENTICATION_UNSPECIFIED")]
        HOOK_AUTHENTICATION_UNSPECIFIED


    } // enum OktaHookAuthentication

} // namespace RubrikSecurityCloud.Types