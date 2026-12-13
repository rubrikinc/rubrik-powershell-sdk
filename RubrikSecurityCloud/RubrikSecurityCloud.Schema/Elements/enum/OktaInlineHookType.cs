// OktaInlineHookType.cs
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
    public enum OktaInlineHookType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "INLINE_HOOK_TYPE_PASSWORD_IMPORT")]
        INLINE_HOOK_TYPE_PASSWORD_IMPORT,

        [EnumMember(Value = "INLINE_HOOK_TYPE_REGISTRATION")]
        INLINE_HOOK_TYPE_REGISTRATION,

        [EnumMember(Value = "INLINE_HOOK_TYPE_SAML")]
        INLINE_HOOK_TYPE_SAML,

        [EnumMember(Value = "INLINE_HOOK_TYPE_TELEPHONY")]
        INLINE_HOOK_TYPE_TELEPHONY,

        [EnumMember(Value = "INLINE_HOOK_TYPE_TOKEN")]
        INLINE_HOOK_TYPE_TOKEN,

        [EnumMember(Value = "INLINE_HOOK_TYPE_UNSPECIFIED")]
        INLINE_HOOK_TYPE_UNSPECIFIED,

        [EnumMember(Value = "INLINE_HOOK_TYPE_USER_INPUT")]
        INLINE_HOOK_TYPE_USER_INPUT


    } // enum OktaInlineHookType

} // namespace RubrikSecurityCloud.Types