// GcpLocationType.cs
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
    public enum GcpLocationType
    {
        [EnumMember(Value = "DUAL_REGION")]
        DUAL_REGION,

        [EnumMember(Value = "MULTI_REGION")]
        MULTI_REGION,

        [EnumMember(Value = "REGION")]
        REGION,

        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN


    } // enum GcpLocationType

} // namespace RubrikSecurityCloud.Types