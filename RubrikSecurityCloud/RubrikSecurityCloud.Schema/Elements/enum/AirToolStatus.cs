// AirToolStatus.cs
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
    public enum AirToolStatus
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "TOOL_STATUS_AUTHORIZED")]
        TOOL_STATUS_AUTHORIZED,

        [EnumMember(Value = "TOOL_STATUS_NONE")]
        TOOL_STATUS_NONE,

        [EnumMember(Value = "TOOL_STATUS_UNAUTHORIZED")]
        TOOL_STATUS_UNAUTHORIZED,

        [EnumMember(Value = "TOOL_STATUS_UNSPECIFIED")]
        TOOL_STATUS_UNSPECIFIED


    } // enum AirToolStatus

} // namespace RubrikSecurityCloud.Types