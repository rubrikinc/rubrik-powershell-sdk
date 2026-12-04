// AgentCloudEnforcementTypeAvailabilityStatus.cs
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
    public enum AgentCloudEnforcementTypeAvailabilityStatus
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "AVAILABLE")]
        AVAILABLE,

        [EnumMember(Value = "FEATURE_NOT_ENABLED")]
        FEATURE_NOT_ENABLED,

        [EnumMember(Value = "NOT_APPLICABLE")]
        NOT_APPLICABLE


    } // enum AgentCloudEnforcementTypeAvailabilityStatus

} // namespace RubrikSecurityCloud.Types