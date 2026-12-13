// OktaEventHookStatus.cs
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
    public enum OktaEventHookStatus
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "EVENT_HOOK_STATUS_ACTIVE")]
        EVENT_HOOK_STATUS_ACTIVE,

        [EnumMember(Value = "EVENT_HOOK_STATUS_INACTIVE")]
        EVENT_HOOK_STATUS_INACTIVE,

        [EnumMember(Value = "EVENT_HOOK_STATUS_UNSPECIFIED")]
        EVENT_HOOK_STATUS_UNSPECIFIED


    } // enum OktaEventHookStatus

} // namespace RubrikSecurityCloud.Types