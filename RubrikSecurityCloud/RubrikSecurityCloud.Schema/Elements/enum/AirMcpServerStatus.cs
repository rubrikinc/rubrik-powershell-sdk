// AirMcpServerStatus.cs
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
    public enum AirMcpServerStatus
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "MCP_SERVER_STATUS_AUTHORIZED")]
        MCP_SERVER_STATUS_AUTHORIZED,

        [EnumMember(Value = "MCP_SERVER_STATUS_NONE")]
        MCP_SERVER_STATUS_NONE,

        [EnumMember(Value = "MCP_SERVER_STATUS_UNAUTHORIZED")]
        MCP_SERVER_STATUS_UNAUTHORIZED,

        [EnumMember(Value = "MCP_SERVER_STATUS_UNSPECIFIED")]
        MCP_SERVER_STATUS_UNSPECIFIED


    } // enum AirMcpServerStatus

} // namespace RubrikSecurityCloud.Types