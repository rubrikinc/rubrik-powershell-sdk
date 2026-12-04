// AgentCloudPolicyErrorType.cs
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
    public enum AgentCloudPolicyErrorType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "INTERNAL")]
        INTERNAL,

        [EnumMember(Value = "INVALID_ARGUMENT")]
        INVALID_ARGUMENT,

        [EnumMember(Value = "NOT_FOUND")]
        NOT_FOUND


    } // enum AgentCloudPolicyErrorType

} // namespace RubrikSecurityCloud.Types