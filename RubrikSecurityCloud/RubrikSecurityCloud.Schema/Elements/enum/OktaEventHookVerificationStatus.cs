// OktaEventHookVerificationStatus.cs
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
    public enum OktaEventHookVerificationStatus
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "EVENT_HOOK_VERIFICATION_STATUS_UNSPECIFIED")]
        EVENT_HOOK_VERIFICATION_STATUS_UNSPECIFIED,

        [EnumMember(Value = "EVENT_HOOK_VERIFICATION_STATUS_UNVERIFIED")]
        EVENT_HOOK_VERIFICATION_STATUS_UNVERIFIED,

        [EnumMember(Value = "EVENT_HOOK_VERIFICATION_STATUS_VERIFIED")]
        EVENT_HOOK_VERIFICATION_STATUS_VERIFIED


    } // enum OktaEventHookVerificationStatus

} // namespace RubrikSecurityCloud.Types