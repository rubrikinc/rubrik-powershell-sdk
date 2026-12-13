// OktaInlineHookStatus.cs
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
    public enum OktaInlineHookStatus
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "INLINE_HOOK_STATUS_ACTIVE")]
        INLINE_HOOK_STATUS_ACTIVE,

        [EnumMember(Value = "INLINE_HOOK_STATUS_INACTIVE")]
        INLINE_HOOK_STATUS_INACTIVE,

        [EnumMember(Value = "INLINE_HOOK_STATUS_UNSPECIFIED")]
        INLINE_HOOK_STATUS_UNSPECIFIED


    } // enum OktaInlineHookStatus

} // namespace RubrikSecurityCloud.Types