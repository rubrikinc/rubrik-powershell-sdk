// AgentCloudScopeMode.cs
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
    public enum AgentCloudScopeMode
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "ALL_EXCEPT")]
        ALL_EXCEPT,

        [EnumMember(Value = "ONLY")]
        ONLY


    } // enum AgentCloudScopeMode

} // namespace RubrikSecurityCloud.Types