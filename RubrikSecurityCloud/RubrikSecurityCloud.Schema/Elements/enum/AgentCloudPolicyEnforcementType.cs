// AgentCloudPolicyEnforcementType.cs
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
    public enum AgentCloudPolicyEnforcementType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "ASK_FALLBACK_TO_BLOCK")]
        ASK_FALLBACK_TO_BLOCK,

        [EnumMember(Value = "ASK_FALLBACK_TO_MONITOR")]
        ASK_FALLBACK_TO_MONITOR,

        [EnumMember(Value = "BLOCK")]
        BLOCK,

        [EnumMember(Value = "MONITOR")]
        MONITOR


    } // enum AgentCloudPolicyEnforcementType

} // namespace RubrikSecurityCloud.Types