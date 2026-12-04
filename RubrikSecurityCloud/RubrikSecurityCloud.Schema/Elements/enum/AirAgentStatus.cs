// AirAgentStatus.cs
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
    public enum AirAgentStatus
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "AGENT_STATUS_AUTHORIZED")]
        AGENT_STATUS_AUTHORIZED,

        [EnumMember(Value = "AGENT_STATUS_NONE")]
        AGENT_STATUS_NONE,

        [EnumMember(Value = "AGENT_STATUS_UNAUTHORIZED")]
        AGENT_STATUS_UNAUTHORIZED,

        [EnumMember(Value = "AGENT_STATUS_UNSPECIFIED")]
        AGENT_STATUS_UNSPECIFIED


    } // enum AirAgentStatus

} // namespace RubrikSecurityCloud.Types