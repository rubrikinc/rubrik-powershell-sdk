// RefreshHarmfulLifecyclePoliciesStatus.cs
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
    public enum RefreshHarmfulLifecyclePoliciesStatus
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "REFRESH_HARMFUL_LIFECYCLE_POLICIES_STATUS_ALREADY_IN_PROGRESS")]
        REFRESH_HARMFUL_LIFECYCLE_POLICIES_STATUS_ALREADY_IN_PROGRESS,

        [EnumMember(Value = "REFRESH_HARMFUL_LIFECYCLE_POLICIES_STATUS_STARTED")]
        REFRESH_HARMFUL_LIFECYCLE_POLICIES_STATUS_STARTED,

        [EnumMember(Value = "REFRESH_HARMFUL_LIFECYCLE_POLICIES_STATUS_UNSPECIFIED")]
        REFRESH_HARMFUL_LIFECYCLE_POLICIES_STATUS_UNSPECIFIED


    } // enum RefreshHarmfulLifecyclePoliciesStatus

} // namespace RubrikSecurityCloud.Types