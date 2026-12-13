// AgentCloudBlockMessageDisclosure.cs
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
    public enum AgentCloudBlockMessageDisclosure
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "POLICY_NAME")]
        POLICY_NAME,

        [EnumMember(Value = "POLICY_NAME_AND_REASONING")]
        POLICY_NAME_AND_REASONING,

        [EnumMember(Value = "REF_ID_ONLY")]
        REF_ID_ONLY


    } // enum AgentCloudBlockMessageDisclosure

} // namespace RubrikSecurityCloud.Types