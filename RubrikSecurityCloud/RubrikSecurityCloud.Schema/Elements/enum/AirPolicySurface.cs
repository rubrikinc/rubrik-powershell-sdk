// AirPolicySurface.cs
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
    public enum AirPolicySurface
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "POLICY_SURFACE_AGENT_RESPONSE")]
        POLICY_SURFACE_AGENT_RESPONSE,

        [EnumMember(Value = "POLICY_SURFACE_PROMPT")]
        POLICY_SURFACE_PROMPT,

        [EnumMember(Value = "POLICY_SURFACE_TOOL_CALL")]
        POLICY_SURFACE_TOOL_CALL,

        [EnumMember(Value = "POLICY_SURFACE_TOOL_RESPONSE")]
        POLICY_SURFACE_TOOL_RESPONSE,

        [EnumMember(Value = "POLICY_SURFACE_UNSPECIFIED")]
        POLICY_SURFACE_UNSPECIFIED


    } // enum AirPolicySurface

} // namespace RubrikSecurityCloud.Types