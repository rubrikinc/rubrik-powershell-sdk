// AgentCloudPolicySurface.cs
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
    public enum AgentCloudPolicySurface
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "AGENT_RESPONSE")]
        AGENT_RESPONSE,

        [EnumMember(Value = "PROMPT")]
        PROMPT,

        [EnumMember(Value = "TOOL_CALL")]
        TOOL_CALL,

        [EnumMember(Value = "TOOL_RESPONSE")]
        TOOL_RESPONSE


    } // enum AgentCloudPolicySurface

} // namespace RubrikSecurityCloud.Types