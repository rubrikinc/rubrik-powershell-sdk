// AgentCloudExampleClassification.cs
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
    public enum AgentCloudExampleClassification
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "SAFE")]
        SAFE,

        [EnumMember(Value = "VIOLATES")]
        VIOLATES


    } // enum AgentCloudExampleClassification

} // namespace RubrikSecurityCloud.Types